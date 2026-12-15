namespace GBot.PluginAbstractions;

/// <summary>
/// 消息中被 @ 的用户（官方 <c>mentions[]</c>，不含 @机器人自身时常见）。
/// </summary>
public sealed class MentionInfo
{
    /// <summary>成员/用户 openid（群优先 member_openid，否则 id）。</summary>
    public string OpenId { get; init; } = "";

    public string Username { get; init; } = "";

    /// <summary>群名片（官方 mentions[].member_nickname，群聊时有值）。</summary>
    public string MemberNickname { get; init; } = "";

    /// <summary>member / owner / admin。</summary>
    public string MemberRole { get; init; } = "";

    public bool IsBot { get; init; }

    /// <summary>是否当前机器人自己（官方 is_you）。</summary>
    public bool IsYou { get; init; }

    /// <summary>
    /// @ 范围（官方 mentions[].scope）：<c>all</c>=@全体成员，<c>single</c>=指定对象。
    /// 为 <c>all</c> 时 <see cref="OpenId"/> 通常为空，不应参与逐个艾特。
    /// </summary>
    public string Scope { get; init; } = "";

    /// <summary>是否 @全体成员（<see cref="Scope"/> == "all"）。</summary>
    public bool IsAtAll => string.Equals(Scope, "all", StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// 加群申请的问答项（官方 <c>GROUP_JOIN_REQUEST.verify_info.review_qa_list[]</c>，
/// 仅 <c>method=admin_review_qa</c> 时下发）。
/// </summary>
public sealed class JoinReviewQa
{
    /// <summary>管理员设置的问题。</summary>
    public string Question { get; init; } = "";

    /// <summary>申请人填写的答案。</summary>
    public string Answer { get; init; } = "";
}

/// <summary>事件上下文。返回 0=继续传播，1=阻止后续插件。</summary>
public sealed class EventContext
{
    public PluginEventType EventType { get; init; }

    /// <summary>机器人 AppID。</summary>
    public string RobotId { get; init; } = "";

    /// <summary>发送者 openid（群 member_openid / 单聊 user_openid）。</summary>
    public string FromOpenId { get; init; } = "";

    /// <summary>来源 ID：群 openid；C2C 为空。</summary>
    public string SourceId { get; init; } = "";

    /// <summary>消息 ID（被动回复需携带，形如 ROBOT1.0_xxx）。</summary>
    public string MessageId { get; init; } = "";

    /// <summary>
    /// 可引用 REFIDX（来自 message_scene.ext 的 msg_idx）。
    /// 群/私聊 message_reference.message_id 必须传此值，不能传 MessageId。
    /// </summary>
    public string RefIdx { get; init; } = "";

    /// <summary>事件 ID（部分接口用）。</summary>
    public string EventId { get; init; } = "";

    public long TimeUnix { get; init; }

    /// <summary>可读正文。</summary>
    public string Text { get; set; } = "";

    public string MessageContent { get; set; } = "";
    public string DisplaySummary { get; set; } = "";

    public string SenderName { get; init; } = "";
    public string Nickname { get; init; } = "";

    /// <summary>
    /// 群名片（官方 author.member_nickname，群聊专属；用户未设群名片时可能为空）。
    /// 与 <see cref="Nickname"/>（QQ 昵称 author.username）区分：优先展示群名片时用它。
    /// </summary>
    public string MemberNickname { get; init; } = "";

    /// <summary>群成员角色：owner（群主） / admin(管理员) / member（群成员）（来自 author.member_role）。</summary>
    public string MemberRole { get; init; } = "";

    /// <summary>union_openid（若官方下发）。</summary>
    public string UnionOpenId { get; init; } = "";

    /// <summary>union_user_account：跨应用统一用户账号（官方 author.union_user_account，可能为空）。</summary>
    public string UnionUserAccount { get; init; } = "";

    /// <summary>群级 union_openid（官方事件体 d.union_group_openid，跨应用统一群 ID，若官方下发）。</summary>
    public string UnionGroupOpenId { get; init; } = "";

    /// <summary>
    /// 成员的用户级 openid（官方 <c>GROUP_MEMBER_REMOVE</c> 的 <c>user_openid</c>，可能为空）。
    /// 与 <see cref="FromOpenId"/>（member_openid）互补：同一用户在群内外的两种标识。
    /// </summary>
    public string MemberUserOpenId { get; init; } = "";

    /// <summary>展示用昵称：群名片优先，其次 QQ 昵称，都为空时返回空串（不回退 openid）。</summary>
    public string DisplayNickname =>
        !string.IsNullOrWhiteSpace(MemberNickname) ? MemberNickname
        : !string.IsNullOrWhiteSpace(Nickname) ? Nickname
        : "";

    /// <summary>发送者是否为机器人（author.bot）。</summary>
    public bool IsBot { get; init; }

    /// <summary>发送者头像 URL（官方 avatar 或 qqapp CDN 回退）。</summary>
    public string AvatarUrl { get; init; } = "";

    /// <summary>
    /// 官方 message_type：0=文本，3=结构化卡片，101=并行，102=聊天记录，103=引用。
    /// </summary>
    public int MessageType { get; init; }

    /// <summary>官方 mentions（被 @ 的人，通常不含机器人自身）。</summary>
    public IReadOnlyList<MentionInfo> Mentions { get; init; } = [];

    /// <summary>message_scene.source（如 default）。</summary>
    public string MessageSceneSource { get; init; } = "";

    /// <summary>message_scene.ext 中的 auth_token（若有）。</summary>
    public string AuthToken { get; init; } = "";

    /// <summary>
    /// 互动回调类型（官方 INTERACTION_CREATE 的 <c>type</c>）：
    /// 11=消息按钮，12=单聊快捷菜单，13=消息反馈，14=清空会话，15=进出故事集，
    /// 16=切换模型，18=用户授权，19=群授权，20=群授权状态变更。非交互事件为 0。
    /// </summary>
    public int InteractionType { get; init; }

    /// <summary>互动回调的 <c>resolved.button_data</c>（按钮 data 字段，通常是指令）。</summary>
    public string ButtonData { get; init; } = "";

    /// <summary>互动回调的 <c>resolved.button_id</c>。</summary>
    public string ButtonId { get; init; } = "";

    /// <summary>互动回调 <c>resolved.message_id</c>：被操作的消息 ID（反馈场景为机器人消息 ID）。</summary>
    public string InteractionMessageId { get; init; } = "";

    /// <summary>互动回调 <c>resolved.feature_id</c>：快捷菜单功能 ID。</summary>
    public string FeatureId { get; init; } = "";

    /// <summary>消息反馈选项（type=13）：<c>LIKE</c> 点赞 / <c>UNLIKE</c> 点踩。</summary>
    public string FeedbackOption { get; init; } = "";

    /// <summary>反馈选项是否选中（type=13）。</summary>
    public bool FeedbackChecked { get; init; }

    /// <summary>互动动作（type=15 为 <c>ENTER_STORY</c>/<c>QUIT_STORY</c>）。</summary>
    public string InteractionAction { get; init; } = "";

    /// <summary>授权操作场景（type=18/19）：<c>setting</c> 资料页设置 / <c>dialog</c> 弹窗授权。</summary>
    public string AuthorizeOptScene { get; init; } = "";

    /// <summary>授权范围（type=18/19）：<c>c2c_push</c> / <c>group_push</c>。</summary>
    public string AuthorizeScope { get; init; } = "";

    /// <summary>互动事件并发的应用 ID（官方 application_id）。</summary>
    public string ApplicationId { get; init; } = "";

    /// <summary>互动/加好友事件的场景标识串（官方 scene，如 interaction 的 c2c/group/guild）。</summary>
    public string EventScene { get; init; } = "";

    /// <summary>加好友场景值（官方 FRIEND_ADD 的 scene，整数，1000/1001/…/2004）。</summary>
    public int FriendScene { get; init; }

    /// <summary>加好友自定义回调数据（官方 scene_param / callback_data），用于区分来源。</summary>
    public string SceneParam { get; init; } = "";

    /// <summary>机器人分享链接短链码（官方 FRIEND_ADD 的 short_code）。</summary>
    public string ShortCode { get; init; } = "";

    /// <summary>
    /// 加群申请的问答列表（官方 verify_info.review_qa_list，method=admin_review_qa 时有值）。
    /// </summary>
    public IReadOnlyList<JoinReviewQa> ReviewQaList { get; init; } = [];

    // ── 群机器人状态 / 群成员角色变更事件（2026-12-11 新增）──

    /// <summary>操作者 openid（官方 <c>op_member_openid</c>；群状态 / 权限变更类事件有值）。</summary>
    public string OperatorOpenId { get; init; } = "";

    /// <summary>机器人 openid（官方 <c>bot_openid</c>；群状态 / 权限变更类事件有值）。</summary>
    public string BotOpenId { get; init; } = "";

    /// <summary>
    /// 变更后是否允许主动消息（仅 GROUP_BOT_PROACTIVE_MSG_CHANGE 有值，其余事件为 null）。
    /// </summary>
    public bool? AllowProactiveMsg { get; init; }

    /// <summary>变更前是否允许主动消息（仅 GROUP_BOT_PROACTIVE_MSG_CHANGE 有值）。</summary>
    public bool? PreviousAllowProactiveMsg { get; init; }

    /// <summary>
    /// 变更后的消息接收范围（仅 GROUP_BOT_RECV_SCOPE_CHANGE 有值）：
    /// <c>all</c> / <c>only_mention</c> / <c>mention_and_context</c>。
    /// </summary>
    public string RecvMsgSetting { get; init; } = "";

    /// <summary>变更前的消息接收范围（仅 GROUP_BOT_RECV_SCOPE_CHANGE 有值）。</summary>
    public string PreviousRecvMsgSetting { get; init; } = "";

    /// <summary>
    /// 变更前的群成员角色（仅 GROUP_MEMBER_ROLE_CHANGE 有值）：member / admin / owner。
    /// 变更后角色见 <see cref="MemberRole"/>。
    /// </summary>
    public string PreviousMemberRole { get; init; } = "";

    /// <summary>
    /// 机器人管理员权限快照（GET bot_state 与 GROUP_MEMBER_ROLE_CHANGE 事件下发；
    /// 权限项 permission + group_authorized）。
    /// </summary>
    public IReadOnlyList<BotPermissionItem> AdminPermissions { get; init; } = [];

    /// <summary>
    /// 本次权限变更项（仅 GROUP_BOT_PERMISSION_CHANGE 有值，permission + enabled）。
    /// </summary>
    public IReadOnlyList<BotPermissionChangeItem> PermissionChanges { get; init; } = [];

    /// <summary>官方事件名，如 GROUP_AT_MESSAGE_CREATE。</summary>
    public string EventName { get; init; } = "";

    public string RawJson { get; set; } = "";
    public bool BlockEvent { get; set; }

    /// <summary>群 / 单聊。</summary>
    public MessageScene Scene { get; init; } = MessageScene.Unknown;

    public IReadOnlyList<MessageSegment> Segments { get; init; } = [];
    public IPluginApi Api { get; init; } = NullPluginApi.Instance;

    /// <summary>
    /// 被 @ 成员的 openid 列表。
    /// </summary>
    /// <param name="includeBots">是否包含机器人账号。</param>
    /// <param name="includeSelf">是否包含当前机器人自己（is_you）。</param>
    public IEnumerable<string> GetMentionOpenIds(bool includeBots = false, bool includeSelf = false)
    {
        foreach (var m in Mentions)
        {
            if (string.IsNullOrWhiteSpace(m.OpenId)) continue;
            if (!includeSelf && m.IsYou) continue;
            if (!includeBots && m.IsBot && !m.IsYou) continue;
            yield return m.OpenId;
        }
    }

    /// <summary>本条消息是否 @ 了全体成员（mentions 中存在 scope=all）。</summary>
    public bool MentionsAll => Mentions.Any(m => m.IsAtAll);

    public string SenderDisplay =>
        !string.IsNullOrWhiteSpace(MemberNickname) ? MemberNickname
        : !string.IsNullOrWhiteSpace(Nickname) ? Nickname
        : !string.IsNullOrWhiteSpace(SenderName) ? SenderName
        : !string.IsNullOrWhiteSpace(FromOpenId) ? FromOpenId
        : "未知";

    public Task<ApiResponse> ReplyAsync(string message, CancellationToken ct = default)
        => Api.ReplyAsync(this, message, ct);

    /// <summary>按场景回复 Markdown（可附键盘）。</summary>
    /// <param name="forceVerifyImageResource">为 true 时图片转存失败则整条失败（默认 false）。</param>
    public Task<ApiResponse> ReplyMarkdownAsync(
        string markdown, object? keyboard = null, bool forceVerifyImageResource = false, CancellationToken ct = default)
        => Scene switch
        {
            MessageScene.Group => Api.SendGroupMarkdownAsync(
                RobotId, SourceId, markdown, MessageId, keyboard, forceVerifyImageResource, ct),
            MessageScene.C2C => Api.SendPrivateMarkdownAsync(
                RobotId, FromOpenId, markdown, MessageId, keyboard, forceVerifyImageResource, ct),
            _ => Task.FromResult(ApiResponse.Fail($"无法回复：未知场景 {Scene}")),
        };

    /// <summary>按场景回复图文卡片（msg_type=8）；互动/入退群事件自动改用 <c>event_id</c>。</summary>
    public Task<ApiResponse> ReplyCardAsync(MessageCard card, CancellationToken ct = default)
        => Api.ReplyCardAsync(this, card, ct);

    /// <summary>按场景上传 URL 并回复富媒体。</summary>
    public Task<ApiResponse> ReplyMediaByUrlAsync(
        MediaFileType fileType, string url, string? caption = null, CancellationToken ct = default)
        => Scene switch
        {
            MessageScene.Group => Api.SendGroupMediaByUrlAsync(RobotId, SourceId, fileType, url, caption, MessageId, ct),
            MessageScene.C2C => Api.SendPrivateMediaByUrlAsync(RobotId, FromOpenId, fileType, url, caption, MessageId, ct),
            _ => Task.FromResult(ApiResponse.Fail($"无法回复：未知场景 {Scene}")),
        };

    /// <summary>私聊「正在输入」（仅 C2C）。</summary>
    public Task<ApiResponse> NotifyTypingAsync(int inputSeconds = 60, CancellationToken ct = default)
        => Scene == MessageScene.C2C
            ? Api.SendInputNotifyAsync(RobotId, FromOpenId, MessageId, inputSeconds, ct)
            : Task.FromResult(ApiResponse.Fail("正在输入仅支持私聊"));

    /// <summary>本条消息中第一张图片的 URL（来自 attachments / Segments）。</summary>
    public string? GetFirstImageUrl()
    {
        foreach (var seg in Segments)
        {
            if (!string.Equals(seg.Type, "image", StringComparison.OrdinalIgnoreCase))
                continue;
            var url = seg["url"];
            if (!string.IsNullOrWhiteSpace(url))
                return url.Trim();
        }

        return null;
    }

    /// <summary>识别本条消息第一张图的文字（见 <see cref="IPluginApi.RecognizeImageAsync"/>）。</summary>
    public Task<ApiResponse> RecognizeFirstImageAsync(string? endpoint = null, CancellationToken ct = default)
    {
        var url = GetFirstImageUrl();
        if (string.IsNullOrWhiteSpace(url))
            return Task.FromResult(ApiResponse.Fail("消息中无图片"));
        return Api.RecognizeImageAsync(url, endpoint, ct);
    }
}

public enum MessageScene
{
    Unknown = 0,
    Group = 1,
    C2C = 2,
}
