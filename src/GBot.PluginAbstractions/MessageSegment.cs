namespace GBot.PluginAbstractions;

/// <summary>简化消息段（从官方 content / attachments 解析）。</summary>
public sealed class MessageSegment
{
    public string Type { get; init; } = "text";
    public Dictionary<string, string> Data { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public string? this[string key]
    {
        get => Data.TryGetValue(key, out var v) ? v : null;
        set
        {
            if (value is null) Data.Remove(key);
            else Data[key] = value;
        }
    }

    public static MessageSegment Text(string text) => new()
    {
        Type = "text",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["text"] = text },
    };

    public static MessageSegment Image(
        string url,
        string? filename = null,
        string? contentType = null,
        int width = 0,
        int height = 0,
        long size = 0) => new()
    {
        Type = "image",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["url"] = url,
            ["file"] = filename ?? "",
            ["content_type"] = contentType ?? "",
            ["width"] = width.ToString(),
            ["height"] = height.ToString(),
            ["size"] = size.ToString(),
        },
    };

public static MessageSegment File(
        string url,
        string? filename = null,
        string? contentType = null,
        long size = 0) => new()
    {
        Type = "file",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["url"] = url ?? "",
            ["file"] = filename ?? "",
            ["content_type"] = contentType ?? "file",
            ["size"] = size.ToString(),
        },
    };

    /// <summary>视频附件（video/mp4 等）。</summary>
    public static MessageSegment Video(
        string url,
        string? filename = null,
        string? contentType = null,
        long size = 0) => new()
    {
        Type = "video",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["url"] = url ?? "",
            ["file"] = filename ?? "",
            ["content_type"] = contentType ?? "video",
            ["size"] = size.ToString(),
        },
    };

    /// <summary>语音附件（可含 ASR 转写、wav 地址）。</summary>
    public static MessageSegment Voice(
        string url,
        string? filename = null,
        string? asrText = null,
        string? wavUrl = null,
        long size = 0) => new()
    {
        Type = "voice",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["url"] = url ?? "",
            ["file"] = filename ?? "",
            ["asr"] = asrText ?? "",
            ["wav_url"] = wavUrl ?? "",
            ["content_type"] = "voice",
            ["size"] = size.ToString(),
        },
    };

    /// <summary>QQ 表情（系统表情 / emoji / 超级表情等）。</summary>
    public static MessageSegment Face(
        string faceType,
        string faceId,
        string? text = null,
        string? extJson = null,
        string? emoji = null) => new()
    {
        Type = "face",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["face_type"] = faceType ?? "",
            ["face_id"] = faceId ?? "",
            ["text"] = text ?? "",
            ["ext"] = extJson ?? "",
            ["emoji"] = emoji ?? "",
        },
    };

    /// <summary>
    /// 引用/回复消息（官方 message_scene.ext 的 ref_msg_idx + msg_elements）。
    /// </summary>
    public static MessageSegment Reply(
        string refMsgIdx,
        string preview,
        string? content = null,
        string? selfMsgIdx = null) => new()
    {
        Type = "reply",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ref_msg_idx"] = refMsgIdx ?? "",
            ["msg_idx"] = selfMsgIdx ?? "",
            ["text"] = content ?? "",
            ["preview"] = preview ?? "",
        },
    };

    /// <summary>QQ 闪传（FlashTransfer）卡片。</summary>
    public static MessageSegment FlashTransfer(
        string filename,
        string? filesetId = null,
        string? coverUrl = null,
        string? schema = null,
        string? rawLink = null) => new()
    {
        Type = "flash_transfer",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["file"] = filename ?? "",
            ["fileset_id"] = filesetId ?? "",
            ["cover"] = coverUrl ?? "",
            ["schema"] = schema ?? "",
            ["url"] = rawLink ?? "",
        },
    };

    /// <summary>消息中被 @ 的人（官方 mentions[]）。</summary>
    /// <remarks>
    /// 保留 5 参重载：可选参数会改变 IL 签名，按旧契约编译的插件会在运行时抛
    /// MissingMethodException。新增字段走独立重载，只增不改。
    /// </remarks>
    public static MessageSegment At(
        string openId,
        string? username = null,
        string? memberRole = null,
        bool isBot = false,
        bool isYou = false)
        => At(openId, username, memberRole, isBot, isYou, null);

    /// <summary>消息中被 @ 的人（官方 mentions[]，含群名片）。</summary>
    /// <param name="memberNickname">群名片（官方 mentions[].member_nickname，群聊时有值）。</param>
    public static MessageSegment At(
        string openId,
        string? username,
        string? memberRole,
        bool isBot,
        bool isYou,
        string? memberNickname) => new()
    {
        Type = "at",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["qq"] = openId ?? "",
            ["openid"] = openId ?? "",
            ["name"] = username ?? "",
            ["member_nickname"] = memberNickname ?? "",
            ["member_role"] = memberRole ?? "",
            ["bot"] = isBot ? "1" : "0",
            ["is_you"] = isYou ? "1" : "0",
        },
    };

    /// <summary>结构化卡片（官方 ark_data，message_type=3）。</summary>
    public static MessageSegment Ark(
        string? prompt = null,
        string? arkType = null,
        string? arkName = null,
        string? title = null,
        string? desc = null,
        string? jumpUrl = null,
        string? preview = null,
        string? source = null,
        string? fieldsJson = null) => new()
    {
        Type = "ark",
        Data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["prompt"] = prompt ?? "",
            ["ark_type"] = arkType ?? "",
            ["ark_name"] = arkName ?? "",
            ["title"] = title ?? "",
            ["desc"] = desc ?? "",
            ["jump_url"] = jumpUrl ?? "",
            ["preview"] = preview ?? "",
            ["source"] = source ?? "",
            ["fields"] = fieldsJson ?? "",
        },
    };
}
