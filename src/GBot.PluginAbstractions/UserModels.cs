using System.Text.Json;
using System.Text.Json.Serialization;

namespace GBot.PluginAbstractions;

/// <summary>
/// 用户基本信息（GET /v2/users/{user_openid}/info，2026-11-16 新增）。
/// 文档：https://bot.q.qq.com/wiki/develop/api-v2/autogen/api/v2_users_user_openid_info.get.html
/// 要求用户与机器人为好友关系，否则接口返回 40184001。
/// </summary>
public sealed class BotUserInfo
{
    /// <summary>跨应用关联用户 openid（绑定了 3 方应用时才有值）。</summary>
    [JsonPropertyName("union_openid")]
    public string UnionOpenId { get; init; } = "";

    /// <summary>用户名（QQ 昵称）。</summary>
    [JsonPropertyName("username")]
    public string UserName { get; init; } = "";

    /// <summary>头像原图地址。</summary>
    [JsonPropertyName("avatar")]
    public string Avatar { get; init; } = "";

    /// <summary>
    /// 用户是否接收主动推送。false 表示用户关闭了「允许主动发送」，
    /// 此时主动私信一定失败，调用方应提前跳过而不是反复重试。
    /// </summary>
    [JsonPropertyName("allow_proactive_msg")]
    public bool AllowProactiveMsg { get; init; } = true;

    /// <summary>从 <see cref="ApiResponse"/> 解析；数据缺失时返回 null。</summary>
    public static BotUserInfo? FromResponse(ApiResponse? response)
    {
        if (response is null || !response.Ok) return null;

        // 官方成功时 body 就是数据本身；兼容被包一层 data 的情况
        if (response.Data is { ValueKind: JsonValueKind.Object } root)
        {
            try { return Unwrap(root).Deserialize<BotUserInfo>(); }
            catch (JsonException) { return null; }
        }

        if (string.IsNullOrWhiteSpace(response.RawJson)) return null;
        try
        {
            using var doc = JsonDocument.Parse(response.RawJson);
            var target = Unwrap(doc.RootElement);
            return target.ValueKind == JsonValueKind.Object
                ? target.Deserialize<BotUserInfo>()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonElement Unwrap(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object) return root;
        if (!root.TryGetProperty("username", out _) &&
            root.TryGetProperty("data", out var inner) &&
            inner.ValueKind == JsonValueKind.Object)
            return inner;
        return root;
    }
}
