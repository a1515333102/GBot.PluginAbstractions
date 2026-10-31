namespace GBot.PluginAbstractions;

/// <summary>卡片类型（官方 <c>card.type</c>）。</summary>
public static class MessageCardTypes
{
    /// <summary>图文卡片：标题 + 描述 + 跳转链接 + 封面图（目前 <c>msg_type=8</c> 仅支持该类型）。</summary>
    public const string Tuwen = "tuwen";
}

/// <summary>
/// 卡片消息（官方 <c>msg_type=8</c> 的 <c>card</c> 字段）。
/// 群聊：<c>POST /v2/groups/{group_openid}/messages</c>；单聊：<c>POST /v2/users/{openid}/messages</c>。
/// </summary>
/// <remarks>
/// 官方对 <c>tuwen</c> 的限制：<c>title</c> 1-50 字符，<c>description</c> 1-200 字符，
/// <c>url</c> / <c>pic_url</c> 必须为 https 且长度 ≤ 1024。<see cref="TryValidate"/> 会做同样的发送前校验
/// （description 允许为空，交由服务端最终判定）。
/// </remarks>
public sealed class MessageCard
{
    /// <summary>title 上限。</summary>
    public const int TitleMaxLength = 50;

    /// <summary>description 上限。</summary>
    public const int DescriptionMaxLength = 200;

    /// <summary>url / pic_url 长度上限。</summary>
    public const int UrlMaxLength = 1024;

    /// <summary>卡片类型，默认 <see cref="MessageCardTypes.Tuwen"/>。</summary>
    public string Type { get; init; } = MessageCardTypes.Tuwen;

    /// <summary>卡片元素（官方 snake_case 字段，如 title / description / url / pic_url）。</summary>
    public Dictionary<string, object?> Content { get; init; } = new(StringComparer.Ordinal);

    /// <summary>图文卡片（点击后跳转 <paramref name="url"/>，封面为 <paramref name="picUrl"/>）。</summary>
    /// <param name="title">标题，1-50 字符。</param>
    /// <param name="description">描述，1-200 字符。</param>
    /// <param name="url">跳转链接，必须为 https，长度 ≤ 1024。</param>
    /// <param name="picUrl">封面图链接，必须为 https，长度 ≤ 1024。</param>
    public static MessageCard Tuwen(string title, string description, string url, string picUrl) => new()
    {
        Type = MessageCardTypes.Tuwen,
        Content = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["title"] = title ?? "",
            ["description"] = description ?? "",
            ["url"] = url ?? "",
            ["pic_url"] = picUrl ?? "",
        },
    };

    /// <summary>转换为官方请求体里的 <c>card</c> 对象：<c>{"type": "...", "content": {...}}</c>。</summary>
    public Dictionary<string, object?> ToPayload() => new(StringComparer.Ordinal)
    {
        ["type"] = Type,
        ["content"] = Content,
    };

    /// <summary>按官方限制校验；不通过时 <paramref name="error"/> 为中文原因。</summary>
    public bool TryValidate(out string? error)
    {
        if (string.IsNullOrWhiteSpace(Type))
        {
            error = "card.type 为空";
            return false;
        }

        if (!string.Equals(Type, MessageCardTypes.Tuwen, StringComparison.OrdinalIgnoreCase))
        {
            error = $"暂不支持的 card.type：{Type}（当前仅支持 {MessageCardTypes.Tuwen}）";
            return false;
        }

        var title = ReadString("title");
        if (title.Length == 0)
        {
            error = "图文卡片 title 不能为空";
            return false;
        }

        if (title.Length > TitleMaxLength)
        {
            error = $"图文卡片 title 超过 {TitleMaxLength} 字符（当前 {title.Length}）";
            return false;
        }

        var description = ReadString("description");
        if (description.Length > DescriptionMaxLength)
        {
            error = $"图文卡片 description 超过 {DescriptionMaxLength} 字符（当前 {description.Length}）";
            return false;
        }

        if (!TryValidateHttpsUrl(ReadString("url"), "url", out error))
            return false;
        if (!TryValidateHttpsUrl(ReadString("pic_url"), "pic_url", out error))
            return false;

        error = null;
        return true;
    }

    private string ReadString(string key)
        => Content.TryGetValue(key, out var value) && value is not null
            ? (value as string ?? value.ToString() ?? "").Trim()
            : "";

    private static bool TryValidateHttpsUrl(string url, string field, out string? error)
    {
        if (url.Length == 0)
        {
            error = $"图文卡片 {field} 不能为空";
            return false;
        }

        if (url.Length > UrlMaxLength)
        {
            error = $"图文卡片 {field} 超过 {UrlMaxLength} 字符（当前 {url.Length}）";
            return false;
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            error = $"图文卡片 {field} 必须是 https 链接：{url}";
            return false;
        }

        error = null;
        return true;
    }
}
