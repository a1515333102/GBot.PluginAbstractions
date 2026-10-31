using System.Text.Json;
using System.Text.Json.Serialization;

namespace GBot.PluginAbstractions;

/// <summary>
/// 素材管理（Markdown 预上传图片）限制，官方文档：
/// https://bot.q.qq.com/wiki/develop/api-v2/server-inter/message/material-management.html
/// </summary>
public static class MediaImageLimits
{
    /// <summary>单张图片大小上限（10MB）。</summary>
    public const long MaxBytes = 10L * 1024 * 1024;

    /// <summary>单机器人有效图片数量上限。</summary>
    public const int MaxCountPerRobot = 100;

    /// <summary>上传任务（upload_id）有效期（小时）。</summary>
    public const int UploadTaskHours = 4;

    /// <summary>图片滑动有效期：最后一次被引用后 90 天（秒）。</summary>
    public const long DefaultTtlSeconds = 90L * 24 * 60 * 60;
}

/// <summary>素材图片支持的 MIME 类型与扩展名对应关系。</summary>
public static class MediaImageContentTypes
{
    public const string Png = "image/png";
    public const string Jpeg = "image/jpeg";
    public const string Gif = "image/gif";
    public const string Webp = "image/webp";

    /// <summary>是否官方支持的图片类型（png / jpeg / gif / webp）。</summary>
    public static bool IsSupported(string? contentType)
        => Normalize(contentType) is Png or Jpeg or Gif or Webp;

    /// <summary>按文件名后缀推断 MIME；不支持的后缀返回 null。</summary>
    public static string? FromFileName(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return null;
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return ext switch
        {
            ".png" => Png,
            ".jpg" or ".jpeg" => Jpeg,
            ".gif" => Gif,
            ".webp" => Webp,
            _ => null,
        };
    }

    /// <summary>官方要求「文件名扩展名与 Content-Type 一致」，发送前先自查。</summary>
    public static bool MatchesFileName(string? fileName, string? contentType)
    {
        var expected = FromFileName(fileName);
        var actual = Normalize(contentType);
        return expected is not null && expected == actual;
    }

    /// <summary>规范化 MIME（去参数、转小写，jpeg 兼容 image/jpg）。</summary>
    public static string Normalize(string? contentType)
    {
        var value = (contentType ?? "").Trim().ToLowerInvariant();
        var semi = value.IndexOf(';');
        if (semi >= 0) value = value[..semi].Trim();
        return value == "image/jpg" ? Jpeg : value;
    }
}

/// <summary>POST /v2/media-images/complete 响应：素材图片引用。</summary>
public sealed class MediaImageRef
{
    /// <summary>图片 ID（查询 / 删除用）。</summary>
    [JsonPropertyName("image_id")]
    public string ImageId { get; init; } = "";

    /// <summary>Markdown 引用链接：<c>qqbot-media://image/v1/&lt;token&gt;</c>。</summary>
    [JsonPropertyName("url")]
    public string Url { get; init; } = "";

    /// <summary>滑动有效期（秒），每次被消息引用后顺延，默认 90 天。</summary>
    [JsonPropertyName("ttl")]
    public long TtlSeconds { get; init; }

    /// <summary>临时预览链接（短时效，勿持久化）。</summary>
    [JsonPropertyName("preview_url")]
    public string PreviewUrl { get; init; } = "";

    /// <summary>从 <see cref="ApiResponse"/> 解析；数据缺失时返回 null。</summary>
    public static MediaImageRef? FromResponse(ApiResponse? response)
    {
        if (response?.Data is not { ValueKind: JsonValueKind.Object } root) return null;
        try { return root.Deserialize<MediaImageRef>(); }
        catch (JsonException) { return null; }
    }

    /// <summary>直接拼一段 Markdown 图片（宽高可选），用于 <c>msg_type=2</c> 消息。</summary>
    /// <param name="alt">图片说明（Markdown alt）。</param>
    /// <param name="widthPx">可选宽度，如 800。</param>
    /// <param name="heightPx">可选高度，如 400。</param>
    public string ToMarkdown(string? alt = null, int widthPx = 0, int heightPx = 0)
    {
        var size = widthPx > 0 && heightPx > 0
            ? $" #{widthPx}px #{heightPx}px"
            : widthPx > 0 ? $" #{widthPx}px" : "";
        return $"![{alt ?? ""}{size}]({Url})";
    }
}

/// <summary>GET /v2/media-images 列表项。</summary>
public sealed class MediaImageInfo
{
    [JsonPropertyName("image_id")]
    public string ImageId { get; init; } = "";

    /// <summary>Markdown 引用链接。</summary>
    [JsonPropertyName("url")]
    public string Url { get; init; } = "";

    [JsonPropertyName("file_name")]
    public string FileName { get; init; } = "";

    /// <summary>临时预览链接（短时效，勿持久化）。</summary>
    [JsonPropertyName("preview_url")]
    public string PreviewUrl { get; init; } = "";

    /// <summary>上传时间（Unix 秒）。</summary>
    [JsonPropertyName("created_at")]
    public long CreatedAt { get; init; }

    /// <summary>过期时间（Unix 秒），每次被引用后顺延。</summary>
    [JsonPropertyName("expires_at")]
    public long ExpiresAt { get; init; }
}

/// <summary>GET /v2/media-images 响应。</summary>
public sealed class MediaImageList
{
    [JsonPropertyName("images")]
    public IReadOnlyList<MediaImageInfo> Images { get; init; } = [];

    /// <summary>下一页游标；为空表示末页。</summary>
    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; init; } = "";

    /// <summary>当前有效图片总数（与 100 张上限同口径）。</summary>
    [JsonPropertyName("total")]
    public long Total { get; init; }

    /// <summary>从 <see cref="ApiResponse"/> 解析；数据缺失时返回 null。</summary>
    public static MediaImageList? FromResponse(ApiResponse? response)
    {
        if (response?.Data is not { ValueKind: JsonValueKind.Object } root) return null;
        try { return root.Deserialize<MediaImageList>(); }
        catch (JsonException) { return null; }
    }
}
