namespace GBot.PluginAbstractions;

/// <summary>宿主提供给插件的 QQ 官方机器人 API（群聊 / 单聊）。</summary>
public interface IPluginApi
{
    /// <summary>通用 REST：相对路径如 /v2/groups/{id}/messages。</summary>
    Task<ApiResponse> CallApiAsync(
        string robotId,
        string method,
        string path,
        object? body = null,
        CancellationToken ct = default);

    // ── 文本 ──────────────────────────────────────────────

    /// <summary>群文本（msg_type=0）。msgId 为空=主动消息。</summary>
    Task<ApiResponse> SendGroupMessageAsync(
        string robotId,
        string groupOpenId,
        string message,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>私聊文本（msg_type=0）。msgId 为空=主动消息。</summary>
    Task<ApiResponse> SendPrivateMessageAsync(
        string robotId,
        string userOpenId,
        string message,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>按事件场景自动回复文本。</summary>
    Task<ApiResponse> ReplyAsync(EventContext context, string message, CancellationToken ct = default);

    // ── 通用 payload / Markdown / 键盘 / ARK / Embed ─────

    /// <summary>群消息自定义 body（自动补 msg_seq；字段名用官方 snake_case）。</summary>
    Task<ApiResponse> SendGroupPayloadAsync(
        string robotId,
        string groupOpenId,
        IDictionary<string, object?> body,
        CancellationToken ct = default);

    /// <summary>私聊自定义 body（自动补 msg_seq）。</summary>
    Task<ApiResponse> SendPrivatePayloadAsync(
        string robotId,
        string userOpenId,
        IDictionary<string, object?> body,
        CancellationToken ct = default);

    /// <summary>
    /// 群 Markdown（msg_type=2）。可附带 keyboard。
    /// <paramref name="forceVerifyImageResource"/> 为 true 时，图片转存失败则整条消息失败（默认 false，保持原行为）。
    /// </summary>
    Task<ApiResponse> SendGroupMarkdownAsync(
        string robotId,
        string groupOpenId,
        string markdown,
        string? msgId = null,
        object? keyboard = null,
        bool forceVerifyImageResource = false,
        CancellationToken ct = default);

    /// <summary>
    /// 私聊 Markdown（msg_type=2）。可附带 keyboard。
    /// <paramref name="forceVerifyImageResource"/> 为 true 时，图片转存失败则整条消息失败（默认 false，保持原行为）。
    /// </summary>
    Task<ApiResponse> SendPrivateMarkdownAsync(
        string robotId,
        string userOpenId,
        string markdown,
        string? msgId = null,
        object? keyboard = null,
        bool forceVerifyImageResource = false,
        CancellationToken ct = default);

    /// <summary>群 ARK（msg_type=3）。ark 为官方结构（template_id + kv）。</summary>
    Task<ApiResponse> SendGroupArkAsync(
        string robotId,
        string groupOpenId,
        object ark,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>私聊 ARK（msg_type=3）。</summary>
    Task<ApiResponse> SendPrivateArkAsync(
        string robotId,
        string userOpenId,
        object ark,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>群 Embed（msg_type=4）。</summary>
    Task<ApiResponse> SendGroupEmbedAsync(
        string robotId,
        string groupOpenId,
        object embed,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>私聊 Embed（msg_type=4）。</summary>
    Task<ApiResponse> SendPrivateEmbedAsync(
        string robotId,
        string userOpenId,
        object embed,
        string? msgId = null,
        CancellationToken ct = default);

    // ── 图文卡片（msg_type=8）────────────────────────────

    /// <summary>
    /// 群图文卡片（msg_type=8，card.type=tuwen）。msgId 为空=主动消息（受频控）。
    /// 文档：https://bot.q.qq.com/wiki/develop/api-v2/autogen/api/v2_groups_group_openid_messages.post.html
    /// </summary>
    Task<ApiResponse> SendGroupCardAsync(
        string robotId,
        string groupOpenId,
        MessageCard card,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>私聊图文卡片（msg_type=8）。</summary>
    Task<ApiResponse> SendPrivateCardAsync(
        string robotId,
        string userOpenId,
        MessageCard card,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>
    /// 按事件场景回复图文卡片。互动 / 入退群等通知事件自动改用 <c>event_id</c>
    /// （这些场景的 <see cref="EventContext.MessageId"/> 是互动 id，不能当 msg_id）。
    /// </summary>
    Task<ApiResponse> ReplyCardAsync(EventContext context, MessageCard card, CancellationToken ct = default);

    // ── 富媒体 ────────────────────────────────────────────

    /// <summary>
    /// 上传群富媒体，返回含 file_info 的响应（srvSendMsg=true 时服务端直接下发）。
    /// Voice：若传入普通音频 url / 非 silk 的 file_data，宿主会先转码为腾讯 silk。
    /// </summary>
    Task<ApiResponse> UploadGroupMediaAsync(
        string robotId,
        string groupOpenId,
        MediaFileType fileType,
        string? url = null,
        string? fileDataBase64 = null,
        bool srvSendMsg = false,
        string? fileName = null,
        CancellationToken ct = default);

    /// <summary>上传私聊富媒体。</summary>
    Task<ApiResponse> UploadPrivateMediaAsync(
        string robotId,
        string userOpenId,
        MediaFileType fileType,
        string? url = null,
        string? fileDataBase64 = null,
        bool srvSendMsg = false,
        string? fileName = null,
        CancellationToken ct = default);

    /// <summary>群富媒体消息（msg_type=7，需已有 file_info）。</summary>
    Task<ApiResponse> SendGroupMediaAsync(
        string robotId,
        string groupOpenId,
        string fileInfo,
        string? caption = null,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>私聊富媒体消息（msg_type=7）。</summary>
    Task<ApiResponse> SendPrivateMediaAsync(
        string robotId,
        string userOpenId,
        string fileInfo,
        string? caption = null,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>上传 URL 并发送群富媒体（两步合一）。</summary>
    Task<ApiResponse> SendGroupMediaByUrlAsync(
        string robotId,
        string groupOpenId,
        MediaFileType fileType,
        string url,
        string? caption = null,
        string? msgId = null,
        CancellationToken ct = default);

    /// <summary>上传 URL 并发送私聊富媒体。</summary>
    Task<ApiResponse> SendPrivateMediaByUrlAsync(
        string robotId,
        string userOpenId,
        MediaFileType fileType,
        string url,
        string? caption = null,
        string? msgId = null,
        CancellationToken ct = default);

    // ── 素材：Markdown 预上传图片（qqbot-media://）──────
    // 文档：https://bot.q.qq.com/wiki/develop/api-v2/server-inter/message/material-management.html
    // 流程：prepare → PUT presigned_url → complete → Markdown 里引用返回的 url

    /// <summary>
    /// 申请图片上传：POST /v2/media-images/prepare。返回 upload_id / presigned_url / expires_in。
    /// 一般直接用 <see cref="UploadMediaImageAsync"/> 一步完成。
    /// </summary>
    /// <param name="fileName">含扩展名的文件名，扩展名须与 <paramref name="contentType"/> 一致。</param>
    /// <param name="fileSize">字节数，≤ 10MB。</param>
    /// <param name="contentType">image/png、image/jpeg、image/gif、image/webp。</param>
    /// <param name="md5">文件 MD5（32 位十六进制）。</param>
    /// <param name="sha1">文件 SHA1（40 位十六进制）。</param>
    Task<ApiResponse> PrepareMediaImageAsync(
        string robotId,
        string fileName,
        long fileSize,
        string contentType,
        string md5,
        string sha1,
        CancellationToken ct = default);

    /// <summary>
    /// 完成图片上传：POST /v2/media-images/complete。返回 image_id / url / ttl / preview_url，
    /// 可用 <see cref="MediaImageRef.FromResponse"/> 解析。
    /// </summary>
    /// <param name="uploadId">prepare 返回的 upload_id（4 小时内有效）。</param>
    /// <param name="md5">上传后 COS 返回的 ETag（即文件 MD5，32 位十六进制）。</param>
    Task<ApiResponse> CompleteMediaImageAsync(
        string robotId,
        string uploadId,
        string md5,
        CancellationToken ct = default);

    /// <summary>
    /// 一步上传图片素材（本地计算 md5/sha1 → prepare → PUT 直传 → complete），返回 complete 响应。
    /// 成功后 Markdown 里引用 <see cref="MediaImageRef.Url"/>（形如 <c>qqbot-media://image/v1/…</c>）。
    /// </summary>
    /// <param name="fileName">文件名，含扩展名（扩展名决定默认 MIME）。</param>
    /// <param name="content">图片二进制，≤ 10MB，仅 png/jpeg/gif/webp。</param>
    /// <param name="contentType">留空则按文件名后缀推断。</param>
    Task<ApiResponse> UploadMediaImageAsync(
        string robotId,
        string fileName,
        byte[] content,
        string? contentType = null,
        CancellationToken ct = default);

    /// <summary>下载公网图片并上传为素材（png/jpeg/gif/webp，≤ 10MB）。</summary>
    Task<ApiResponse> UploadMediaImageFromUrlAsync(
        string robotId,
        string imageUrl,
        string? fileName = null,
        string? contentType = null,
        CancellationToken ct = default);

    /// <summary>
    /// 查询有效图片：GET /v2/media-images?cursor=…（按上传时间倒序，游标翻页）。
    /// 响应可用 <see cref="MediaImageList.FromResponse"/> 解析。
    /// </summary>
    Task<ApiResponse> ListMediaImagesAsync(
        string robotId,
        string? cursor = null,
        CancellationToken ct = default);

    /// <summary>删除图片并释放配额：DELETE /v2/media-images/{image_id}/delete。</summary>
    Task<ApiResponse> DeleteMediaImageAsync(
        string robotId,
        string imageId,
        CancellationToken ct = default);

    // ── 输入状态 / 流式（C2C）────────────────────────────

    /// <summary>私聊「正在输入」（msg_type=6）。群聊无效。</summary>
    Task<ApiResponse> SendInputNotifyAsync(
        string robotId,
        string userOpenId,
        string msgId,
        int inputSeconds = 60,
        CancellationToken ct = default);

    /// <summary>
    /// 私聊流式分片（仅 C2C；群聊不支持）。
    /// state=1 中间更新，state=10 结束（建议 content 以 \n 结尾）；首次可不带 streamId。
    /// </summary>
    Task<ApiResponse> SendPrivateStreamAsync(
        string robotId,
        string userOpenId,
        string markdown,
        int state,
        string? streamId = null,
        int index = 0,
        string? msgId = null,
        CancellationToken ct = default);

    // ── 撤回 ──────────────────────────────────────────────

    /// <summary>撤回群消息（机器人自己发的，或管理员撤回群成员消息）。</summary>
    Task<ApiResponse> RecallGroupMessageAsync(
        string robotId,
        string groupOpenId,
        string messageId,
        CancellationToken ct = default);

    /// <summary>撤回私聊消息（机器人自己发的）。</summary>
    Task<ApiResponse> RecallPrivateMessageAsync(
        string robotId,
        string userOpenId,
        string messageId,
        CancellationToken ct = default);

    // ── 用户资料（需与机器人有好友关系）──────────────────

    /// <summary>
    /// 获取用户基本信息：GET /v2/users/{user_openid}/info
    /// （username / avatar / union_openid / allow_proactive_msg）。
    /// 要求用户与机器人为好友关系，否则返回 <see cref="OfficialErrorCodes.NoFriendRelation"/>（40184001）；
    /// 响应可用 <see cref="BotUserInfo.FromResponse"/> 解析。
    /// </summary>
    Task<ApiResponse> GetUserInfoAsync(
        string robotId,
        string userOpenId,
        CancellationToken ct = default);

    // ── 群资料（内邀能力，无权限时会失败）────────────────

    /// <summary>获取群基础信息：GET /v2/groups/{group_openid}/info（群名、人数等）。</summary>
    Task<ApiResponse> GetGroupInfoAsync(
        string robotId,
        string groupOpenId,
        CancellationToken ct = default);

    /// <summary>获取机器人群内状态：GET /v2/groups/{group_openid}/bot_state（含 admin_permissions 管理员权限快照）。</summary>
    Task<ApiResponse> GetGroupBotStateAsync(
        string robotId,
        string groupOpenId,
        CancellationToken ct = default);

    /// <summary>
    /// 查询群公告列表（分页）：GET /v2/groups/{group_openid}/announces（2026-12-11 新增，30 QPS）。
    /// 返回公告与入群须知合并列表（入群须知仅在首页出现且排在最前），按时间倒序；
    /// 响应可用 <see cref="GroupAnnouncementList.FromResponse"/> 解析。无权限时返回 11253。
    /// </summary>
    /// <param name="cursor">分页游标；首页传 null/空。</param>
    /// <param name="limit">单页数量，默认 10，最大 50。</param>
    Task<ApiResponse> GetGroupAnnouncementsAsync(
        string robotId,
        string groupOpenId,
        string? cursor = null,
        int? limit = null,
        CancellationToken ct = default);

    /// <summary>
    /// 拉取入群申请列表（分页）：GET /v2/groups/{group_openid}/join_request_list。
    /// 机器人须为群管理员。响应见 <see cref="GroupJoinRequestList"/>。
    /// </summary>
    /// <param name="cursor">分页游标；首次可不传。</param>
    /// <param name="limit">单页数量，默认 20，最大 100。</param>
    Task<ApiResponse> GetGroupJoinRequestListAsync(
        string robotId,
        string groupOpenId,
        string? cursor = null,
        int? limit = null,
        CancellationToken ct = default);

    /// <summary>
    /// 审批入群申请：POST /v2/groups/{group_openid}/approval_join_request/{member_openid}。
    /// <paramref name="op"/> 为 <c>approve</c> / <c>decline</c>；机器人须为群管理员。
    /// </summary>
    Task<ApiResponse> ApproveGroupJoinRequestAsync(
        string robotId,
        string groupOpenId,
        string memberOpenId,
        string op,
        string? joinRequestId = null,
        string? rejectReason = null,
        bool addToMemberBlacklist = false,
        CancellationToken ct = default);

    /// <summary>
    /// 查询群禁言状态：GET /v2/groups/{group_openid}/restrict_chat_setting。
    /// 含全员禁言规则与成员级禁言列表；机器人须为群管理员。响应见 <see cref="GroupRestrictChatSetting"/>。
    /// </summary>
    Task<ApiResponse> GetGroupRestrictChatSettingAsync(
        string robotId,
        string groupOpenId,
        CancellationToken ct = default);

    /// <summary>
    /// 设置群成员禁言：POST /v2/groups/{group_openid}/restrict_chat_setting。
    /// 每项 <see cref="GroupSetMemberMuteState.Op"/> 为 <c>add</c> / <c>update</c> / <c>del</c>；单次最多 10 个；机器人须为群管理员。
    /// </summary>
    Task<ApiResponse> SetGroupMemberMuteAsync(
        string robotId,
        string groupOpenId,
        IReadOnlyList<GroupSetMemberMuteState> members,
        CancellationToken ct = default);

    /// <summary>
    /// 获取群成员列表（分页，每页最多 30）：GET /v2/groups/{group_openid}/members。
    /// 白名单内邀；响应见 <see cref="GroupMemberList"/>。
    /// </summary>
    /// <param name="cursor">分页游标；首次可不传或传空串；后续传上一页的 <c>next_cursor</c>。</param>
    Task<ApiResponse> GetGroupMembersAsync(
        string robotId,
        string groupOpenId,
        string? cursor = null,
        CancellationToken ct = default);

    /// <summary>
    /// 获取指定群成员信息：GET /v2/groups/{group_openid}/members/{member_openid}。
    /// 白名单内邀；响应见 <see cref="GroupMemberInfo"/>。成功时会写入角色缓存。
    /// </summary>
    Task<ApiResponse> GetGroupMemberAsync(
        string robotId,
        string groupOpenId,
        string memberOpenId,
        CancellationToken ct = default);

    /// <summary>
    /// 群成员批量移除：POST /v2/groups/{group_openid}/batch_remove_members。
    /// 单次最多 20 人；可选同时加入群黑名单；白名单内邀；响应见 <see cref="GroupBatchRemoveMembersResult"/>。
    /// </summary>
    Task<ApiResponse> BatchRemoveGroupMembersAsync(
        string robotId,
        string groupOpenId,
        IReadOnlyList<string> memberOpenIds,
        bool addToMemberBlacklist = false,
        CancellationToken ct = default);

    /// <summary>
    /// 查询群黑名单（分页）：GET /v2/groups/{group_openid}/member_blacklist。
    /// 白名单内邀；响应见 <see cref="GroupMemberBlacklist"/>。
    /// </summary>
    /// <param name="limit">单页数量，默认 20，最大 100。</param>
    Task<ApiResponse> GetGroupMemberBlacklistAsync(
        string robotId,
        string groupOpenId,
        string? cursor = null,
        int? limit = null,
        CancellationToken ct = default);

    /// <summary>
    /// 群黑名单操作：POST /v2/groups/{group_openid}/member_blacklist。
    /// <paramref name="op"/> 为 <c>add</c> / <c>del</c>；单次最多 20 人；目标仍在群内时无法拉黑；白名单内邀；响应见 <see cref="GroupMemberBlacklistOpResult"/>。
    /// </summary>
    Task<ApiResponse> UpdateGroupMemberBlacklistAsync(
        string robotId,
        string groupOpenId,
        string op,
        IReadOnlyList<string> memberOpenIds,
        CancellationToken ct = default);

    /// <summary>
    /// 查询入群自动审批策略列表（分页）：GET /v2/groups/join_approval_strategy。
    /// 响应见 <see cref="GroupJoinApprovalStrategyList"/>。
    /// </summary>
    Task<ApiResponse> GetGroupJoinApprovalStrategiesAsync(
        string robotId,
        string? cursor = null,
        int? limit = null,
        CancellationToken ct = default);

    /// <summary>
    /// 创建入群自动审批策略：POST /v2/groups/join_approval_strategy。
    /// <paramref name="groupOpenIds"/> 与 <paramref name="groupIds"/> 二选一必填（互斥，最多各 100）；响应见 <see cref="GroupJoinApprovalStrategyCreated"/>。
    /// </summary>
    Task<ApiResponse> CreateGroupJoinApprovalStrategyAsync(
        string robotId,
        IReadOnlyList<string>? groupOpenIds = null,
        IReadOnlyList<string>? groupIds = null,
        string? isEnable = null,
        string? expireAt = null,
        string? remark = null,
        CancellationToken ct = default);

    /// <summary>
    /// 修改入群自动审批策略：PATCH /v2/groups/join_approval_strategy/{strategy_id}。
    /// 可改启用状态、过期时间、备注，或通过 <paramref name="groupAction"/> 增删关联群；响应见 <see cref="GroupJoinApprovalStrategyUpdated"/>。
    /// </summary>
    Task<ApiResponse> UpdateGroupJoinApprovalStrategyAsync(
        string robotId,
        string strategyId,
        string? isEnable = null,
        string? expireAt = null,
        string? remark = null,
        GroupJoinApprovalGroupAction? groupAction = null,
        CancellationToken ct = default);

    /// <summary>
    /// 删除入群自动审批策略：DELETE /v2/groups/join_approval_strategy/{strategy_id}。
    /// </summary>
    Task<ApiResponse> DeleteGroupJoinApprovalStrategyAsync(
        string robotId,
        string strategyId,
        CancellationToken ct = default);

    /// <summary>
    /// 执行入群自动审批策略（异步全量扫描）：POST /v2/groups/join_approval_strategy/{strategy_id}/execute。
    /// 命中白名单的入群申请自动通过；约 10 分钟完成。
    /// </summary>
    Task<ApiResponse> ExecuteGroupJoinApprovalStrategyAsync(
        string robotId,
        string strategyId,
        CancellationToken ct = default);

    /// <summary>
    /// 修改入群自动审批策略白名单：POST /v2/groups/join_approval_strategy/{strategy_id}/whitelist_users。
    /// <paramref name="op"/> 为 <c>add</c> / <c>del</c>；单次最多 10000 个 QQ 号（字符串）；响应见 <see cref="GroupJoinApprovalWhitelistResult"/>。
    /// </summary>
    Task<ApiResponse> UpdateGroupJoinApprovalWhitelistAsync(
        string robotId,
        string strategyId,
        string op,
        IReadOnlyList<string> whitelistUsers,
        CancellationToken ct = default);

    // ── 自定义菜单 / 指令面板 ────────────────────────────
    // 文档：https://bot.q.qq.com/wiki/develop/api-v2/server-inter/menu-panel/

    /// <summary>查询全局自定义菜单：GET /v2/menu（仅 C2C 底部菜单）。</summary>
    Task<ApiResponse> GetGlobalMenuAsync(string robotId, CancellationToken ct = default);

    /// <summary>
    /// 修改全局自定义菜单：PUT /v2/menu。
    /// <paramref name="menu"/> 为空则按官方语义传入空 menu；会覆盖完整菜单配置。
    /// </summary>
    Task<ApiResponse> UpdateGlobalMenuAsync(
        string robotId,
        BotMenu? menu,
        CancellationToken ct = default);

    /// <summary>
    /// 查询指令面板列表：GET /v2/panels。
    /// <paramref name="scope"/> 必填：c2c / group / channel / dm。
    /// </summary>
    Task<ApiResponse> GetCommandPanelsAsync(
        string robotId,
        string scope,
        string? cursor = null,
        int? limit = null,
        CancellationToken ct = default);

    /// <summary>
    /// 创建指令面板：POST /v2/panels。
    /// <paramref name="scope"/>：c2c / group / channel / dm；
    /// <paramref name="targetType"/>：all / specific（channel/dm 仅 all）。
    /// </summary>
    Task<ApiResponse> CreateCommandPanelAsync(
        string robotId,
        string scope,
        BotCommandPanel panel,
        string? targetType = null,
        IReadOnlyList<string>? userOpenIds = null,
        IReadOnlyList<string>? groupOpenIds = null,
        CancellationToken ct = default);

    /// <summary>查询指令面板详情：GET /v2/panels/{panel_id}。</summary>
    Task<ApiResponse> GetCommandPanelAsync(
        string robotId,
        string panelId,
        CancellationToken ct = default);

    /// <summary>修改指令面板内容：PUT /v2/panels/{panel_id}（不影响关联对象）。</summary>
    Task<ApiResponse> UpdateCommandPanelAsync(
        string robotId,
        string panelId,
        BotCommandPanel panel,
        CancellationToken ct = default);

    /// <summary>删除指令面板：DELETE /v2/panels/{panel_id}。</summary>
    Task<ApiResponse> DeleteCommandPanelAsync(
        string robotId,
        string panelId,
        CancellationToken ct = default);

    /// <summary>
    /// 修改指令面板关联对象：PUT /v2/panels/{panel_id}/target。
    /// <paramref name="op"/>：add / del；c2c 用 userOpenIds，group 用 groupOpenIds。
    /// </summary>
    Task<ApiResponse> UpdateCommandPanelTargetsAsync(
        string robotId,
        string panelId,
        string op,
        IReadOnlyList<string>? userOpenIds = null,
        IReadOnlyList<string>? groupOpenIds = null,
        CancellationToken ct = default);

    // ── 群成员角色（宿主缓存）────────────────────────────

    /// <summary>
    /// 写入群成员角色缓存。宿主在分发群消息时会自动调用；插件也可补充。
    /// <paramref name="memberRole"/> 为 <c>owner</c> / <c>admin</c> / <c>member</c>。
    /// </summary>
    void RememberGroupMemberRole(
        string robotId,
        string groupOpenId,
        string memberOpenId,
        string memberRole);

    /// <summary>
    /// 读取群成员角色缓存：<c>owner</c> / <c>admin</c> / <c>member</c>；未知返回空字符串。
    /// 优先用消息事件写入的缓存；也可调用 <see cref="GetGroupMemberAsync"/> 拉取后自行 <see cref="RememberGroupMemberRole"/>。
    /// </summary>
    string GetGroupMemberRole(string robotId, string groupOpenId, string memberOpenId);

    /// <summary>是否群主或管理员（基于宿主角色缓存；未知为 false）。</summary>
    bool IsGroupOwnerOrAdmin(string robotId, string groupOpenId, string memberOpenId);

    // ── 图片识别（第三方 OCR，非 QQ 官方）────────────────

    /// <summary>
    /// 图片文字识别：向识别服务 POST <c>{"url": imageUrl}</c>，成功时 <see cref="ApiResponse.Message"/> 为识别文本。
    /// <paramref name="endpoint"/> 为空则用宿主设置里的图片识别地址。
    /// </summary>
    Task<ApiResponse> RecognizeImageAsync(
        string imageUrl,
        string? endpoint = null,
        CancellationToken ct = default);

    /// <summary>指定 AppId 的官方网关是否已 READY（能收群消息/艾特以刷新 msg_id）。</summary>
    bool IsGatewayReady(string robotId);

    /// <summary>
    /// 当前会话网关收发计数（自本次连接起；重连会清零）。
    /// <see cref="GatewayTrafficInfo.Received"/> 为网关入站帧，<see cref="GatewayTrafficInfo.Sent"/> 为宿主发出的 API 次数。
    /// </summary>
    GatewayTrafficInfo GetGatewayTraffic(string robotId);

    /// <summary>
    /// 宿主侧机器人列表（已配置账号 + 当前会话状态），含是否在线。
    /// 插件设置用来勾选，避免手填 AppID。
    /// </summary>
    IReadOnlyList<OnlineRobotInfo> ListRobots();

    void LogInfo(string message);
    void LogWarning(string message);
    void LogError(string message);
}
