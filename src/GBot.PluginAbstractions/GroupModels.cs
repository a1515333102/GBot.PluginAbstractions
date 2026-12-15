using System.Text.Json;
using System.Text.Json.Serialization;

namespace GBot.PluginAbstractions;

/// <summary>
/// GET /v2/groups/{group_openid}/info 响应。
/// 2026-12-11 起新增 union_group_openid / owner_openid / owner_union_openid，限频 30 次/秒。
/// </summary>
public sealed class GroupInfo
{
    [JsonPropertyName("group_openid")]
    public string GroupOpenId { get; init; } = "";

    [JsonPropertyName("group_name")]
    public string GroupName { get; init; } = "";

    [JsonPropertyName("group_finger_memo")]
    public string GroupFingerMemo { get; init; } = "";

    [JsonPropertyName("group_class_text")]
    public string GroupClassText { get; init; } = "";

    [JsonPropertyName("group_tags")]
    public IReadOnlyList<string> GroupTags { get; init; } = [];

    [JsonPropertyName("group_member_num")]
    public int GroupMemberNum { get; init; }

    /// <summary>跨应用关联群 openid（绑定了 3 方应用时才有值）。</summary>
    [JsonPropertyName("union_group_openid")]
    public string UnionGroupOpenId { get; init; } = "";

    /// <summary>群主 openid。</summary>
    [JsonPropertyName("owner_openid")]
    public string OwnerOpenId { get; init; } = "";

    /// <summary>群主在应用/开放平台下的统一标识（如有）。</summary>
    [JsonPropertyName("owner_union_openid")]
    public string OwnerUnionOpenId { get; init; } = "";
}

/// <summary>
/// GET /v2/groups/{group_openid}/bot_state 响应。
/// 2026-12-11 起新增 admin_permissions（机器人管理员权限项及群主授权状态）。
/// </summary>
public sealed class GroupBotState
{
    [JsonPropertyName("member_openid")]
    public string MemberOpenId { get; init; } = "";

    /// <summary>入群时间（RFC3339）。</summary>
    [JsonPropertyName("joined_at")]
    public string JoinedAt { get; init; } = "";

    [JsonPropertyName("allow_proactive_msg")]
    public bool AllowProactiveMsg { get; init; }

    /// <summary>all / only_mention / mention_and_context</summary>
    [JsonPropertyName("recv_msg_setting")]
    public string RecvMsgSetting { get; init; } = "";

    /// <summary>member / owner / admin</summary>
    [JsonPropertyName("member_role")]
    public string MemberRole { get; init; } = "";

    /// <summary>
    /// 机器人管理员权限项及群主授权状态（固定 3 项：
    /// remove_member / recall_others_message / at_all_members；非管理员时为空）。
    /// </summary>
    [JsonPropertyName("admin_permissions")]
    public IReadOnlyList<BotPermissionItem> AdminPermissions { get; init; } = [];
}

/// <summary>
/// 机器人管理员权限项（bot_state.admin_permissions[] 与 GROUP_MEMBER_ROLE_CHANGE.admin_permissions[]）。
/// </summary>
public sealed class BotPermissionItem
{
    /// <summary>remove_member / recall_others_message / at_all_members</summary>
    [JsonPropertyName("permission")]
    public string Permission { get; init; } = "";

    /// <summary>群主是否授权机器人使用该项。</summary>
    [JsonPropertyName("group_authorized")]
    public bool GroupAuthorized { get; init; }
}

/// <summary>群管理修改机器人权限时的单项变更（GROUP_BOT_PERMISSION_CHANGE.changes[]）。</summary>
public sealed class BotPermissionChangeItem
{
    /// <summary>remove_member / recall_others_message / at_all_members</summary>
    [JsonPropertyName("permission")]
    public string Permission { get; init; } = "";

    /// <summary>变更后是否开启。</summary>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; }
}

/// <summary>
/// 群公告 / 入群须知（GET /v2/groups/{group_openid}/announces 响应 announces[]，2026-12-11 新增）。
/// 文档：https://bot.q.qq.com/wiki/develop/api-v2/autogen/api/v2_groups_group_openid_announces.get.html
/// </summary>
public sealed class GroupAnnouncement
{
    /// <summary>公告内容。</summary>
    [JsonPropertyName("content")]
    public string Content { get; init; } = "";

    /// <summary>发布时间（RFC3339）。</summary>
    [JsonPropertyName("publish_time")]
    public string PublishTime { get; init; } = "";

    /// <summary>是否置顶（入群须知恒为 false）。</summary>
    [JsonPropertyName("pinned")]
    public bool Pinned { get; init; }

    /// <summary>发布人 openid。</summary>
    [JsonPropertyName("publisher_openid")]
    public string PublisherOpenId { get; init; } = "";

    /// <summary>发布人昵称。</summary>
    [JsonPropertyName("publisher_name")]
    public string PublisherName { get; init; } = "";

    /// <summary>已读人数（入群须知恒为 0）。</summary>
    [JsonPropertyName("read_count")]
    public int ReadCount { get; init; }

    /// <summary>图片 URL 列表。</summary>
    [JsonPropertyName("images")]
    public IReadOnlyList<string> Images { get; init; } = [];

    /// <summary>类型：<c>announcement</c>=公告 / <c>instruction</c>=入群须知。</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "";

    /// <summary>是否为入群须知（type == instruction）。</summary>
    public bool IsInstruction => string.Equals(Type, "instruction", StringComparison.OrdinalIgnoreCase);
}

/// <summary>GET /v2/groups/{group_openid}/announces 响应。</summary>
public sealed class GroupAnnouncementList
{
    /// <summary>
    /// 公告与入群须知合并列表，按时间倒序；入群须知仅在首页出现且排在最前。
    /// </summary>
    [JsonPropertyName("announces")]
    public IReadOnlyList<GroupAnnouncement> Announces { get; init; } = [];

    /// <summary>下一页游标；空串表示没有更多。</summary>
    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; init; } = "";

    /// <summary>从 <see cref="ApiResponse"/> 解析；数据缺失时返回 null。</summary>
    public static GroupAnnouncementList? FromResponse(ApiResponse? response)
    {
        if (response is null || !response.Ok) return null;
        if (response.Data is { ValueKind: System.Text.Json.JsonValueKind.Object } root)
        {
            try
            {
                var target = Unwrap(root);
                return target.ValueKind == System.Text.Json.JsonValueKind.Object
                    ? target.Deserialize<GroupAnnouncementList>()
                    : null;
            }
            catch (System.Text.Json.JsonException) { return null; }
        }
        if (string.IsNullOrWhiteSpace(response.RawJson)) return null;
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(response.RawJson);
            var target = Unwrap(doc.RootElement);
            return target.ValueKind == System.Text.Json.JsonValueKind.Object
                ? target.Deserialize<GroupAnnouncementList>()
                : null;
        }
        catch (System.Text.Json.JsonException)
        {
            return null;
        }
    }

    private static System.Text.Json.JsonElement Unwrap(System.Text.Json.JsonElement root)
    {
        if (root.ValueKind != System.Text.Json.JsonValueKind.Object) return root;
        if (!root.TryGetProperty("announces", out _) &&
            root.TryGetProperty("data", out var inner) &&
            inner.ValueKind == System.Text.Json.JsonValueKind.Object)
            return inner;
        return root;
    }
}

/// <summary>GROUP_JOIN_REQUEST 事件体（网关帧中的 d）。</summary>
public sealed class GroupJoinRequest
{
    [JsonPropertyName("group_openid")]
    public string GroupOpenId { get; init; } = "";

    /// <summary>申请 ID，审批接口需回传。</summary>
    [JsonPropertyName("join_request_id")]
    public string JoinRequestId { get; init; } = "";

    [JsonPropertyName("risk_tips")]
    public string RiskTips { get; init; } = "";

    [JsonPropertyName("union_openid")]
    public string UnionOpenId { get; init; } = "";

    [JsonPropertyName("member_openid")]
    public string MemberOpenId { get; init; } = "";

    [JsonPropertyName("username")]
    public string Username { get; init; } = "";

    /// <summary>申请时间（RFC3339）。</summary>
    [JsonPropertyName("apply_at")]
    public string ApplyAt { get; init; } = "";

    /// <summary>self_apply / invited</summary>
    [JsonPropertyName("apply_source")]
    public string ApplySource { get; init; } = "";

    /// <summary>邀请人 openid（apply_source=invited 时有效）。</summary>
    [JsonPropertyName("invited_by")]
    public string InvitedBy { get; init; } = "";

    [JsonPropertyName("bot")]
    public bool Bot { get; init; }

    [JsonPropertyName("verify_info")]
    public GroupJoinVerifyInfo? VerifyInfo { get; init; }

    [JsonPropertyName("auto_approved")]
    public GroupJoinAutoApproved? AutoApproved { get; init; }
}

public sealed class GroupJoinVerifyInfo
{
    /// <summary>verify_message / admin_review_qa</summary>
    [JsonPropertyName("method")]
    public string Method { get; init; } = "";

    [JsonPropertyName("verify_message")]
    public string VerifyMessage { get; init; } = "";

    [JsonPropertyName("review_qa_list")]
    public IReadOnlyList<GroupJoinReviewQa> ReviewQaList { get; init; } = [];
}

public sealed class GroupJoinReviewQa
{
    [JsonPropertyName("question")]
    public string Question { get; init; } = "";

    [JsonPropertyName("answer")]
    public string Answer { get; init; } = "";
}

public sealed class GroupJoinAutoApproved
{
    [JsonPropertyName("strategy_id")]
    public string StrategyId { get; init; } = "";
}

/// <summary>GET /v2/groups/{group_openid}/join_request_list 响应。</summary>
public sealed class GroupJoinRequestList
{
    [JsonPropertyName("list")]
    public IReadOnlyList<GroupJoinRequest> List { get; init; } = [];

    /// <summary>下一页游标；空串表示已到末页。</summary>
    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; init; } = "";
}

/// <summary>GET /v2/groups/{group_openid}/restrict_chat_setting 响应。</summary>
public sealed class GroupRestrictChatSetting
{
    [JsonPropertyName("global_rule")]
    public GroupGlobalMuteRule? GlobalRule { get; init; }

    /// <summary>当前处于禁言中的成员（不含已过期）。</summary>
    [JsonPropertyName("members")]
    public IReadOnlyList<GroupMemberMuteState> Members { get; init; } = [];
}

public sealed class GroupGlobalMuteRule
{
    /// <summary>none / always / schedule</summary>
    [JsonPropertyName("mode")]
    public string Mode { get; init; } = "";

    [JsonPropertyName("schedule_rules")]
    public IReadOnlyList<GroupMuteScheduleRule> ScheduleRules { get; init; } = [];

    [JsonPropertyName("recurring_rules")]
    public IReadOnlyList<GroupMuteRecurringRule> RecurringRules { get; init; } = [];
}

public sealed class GroupMuteScheduleRule
{
    [JsonPropertyName("task_id")]
    public string TaskId { get; init; } = "";

    /// <summary>RFC3339</summary>
    [JsonPropertyName("start_at")]
    public string StartAt { get; init; } = "";

    /// <summary>RFC3339</summary>
    [JsonPropertyName("end_at")]
    public string EndAt { get; init; } = "";

    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; }
}

public sealed class GroupMuteRecurringRule
{
    [JsonPropertyName("task_id")]
    public string TaskId { get; init; } = "";

    /// <summary>1=周一 … 7=周日。</summary>
    [JsonPropertyName("weekdays")]
    public IReadOnlyList<int> Weekdays { get; init; } = [];

    /// <summary>HH:mm（北京时间）</summary>
    [JsonPropertyName("start_time")]
    public string StartTime { get; init; } = "";

    /// <summary>HH:mm（北京时间）；小于 start_time 表示跨天。</summary>
    [JsonPropertyName("end_time")]
    public string EndTime { get; init; } = "";

    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; }
}

public sealed class GroupMemberMuteState
{
    [JsonPropertyName("member_openid")]
    public string MemberOpenId { get; init; } = "";

    /// <summary>RFC3339</summary>
    [JsonPropertyName("mute_expire_at")]
    public string MuteExpireAt { get; init; } = "";

    [JsonPropertyName("username")]
    public string Username { get; init; } = "";

    [JsonPropertyName("union_openid")]
    public string UnionOpenId { get; init; } = "";
}

/// <summary>POST /v2/groups/{group_openid}/restrict_chat_setting 请求项。</summary>
public sealed class GroupSetMemberMuteState
{
    /// <summary>add / update / del</summary>
    [JsonPropertyName("op")]
    public string Op { get; init; } = "";

    [JsonPropertyName("member_openid")]
    public string MemberOpenId { get; init; } = "";

    /// <summary>RFC3339；op=del 时可传空串表示立即解除。</summary>
    [JsonPropertyName("mute_expire_at")]
    public string? MuteExpireAt { get; init; }
}

/// <summary>GET /v2/groups/join_approval_strategy 响应。</summary>
public sealed class GroupJoinApprovalStrategyList
{
    [JsonPropertyName("strategies")]
    public IReadOnlyList<GroupJoinApprovalStrategy> Strategies { get; init; } = [];

    /// <summary>下一页游标；空串表示已到末页。</summary>
    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; init; } = "";
}

/// <summary>入群自动审批策略。</summary>
public sealed class GroupJoinApprovalStrategy
{
    [JsonPropertyName("strategy_id")]
    public string StrategyId { get; init; } = "";

    [JsonPropertyName("group_openids")]
    public IReadOnlyList<string> GroupOpenIds { get; init; } = [];

    /// <summary>关联 QQ 群号（创建时用 group_ids 时返回）。</summary>
    [JsonPropertyName("group_ids")]
    public IReadOnlyList<string> GroupIds { get; init; } = [];

    [JsonPropertyName("whitelist_user_count")]
    public int WhitelistUserCount { get; init; }

    /// <summary>on / off</summary>
    [JsonPropertyName("is_enable")]
    public string IsEnable { get; init; } = "";

    /// <summary>RFC3339</summary>
    [JsonPropertyName("expire_at")]
    public string ExpireAt { get; init; } = "";

    /// <summary>RFC3339</summary>
    [JsonPropertyName("created_at")]
    public string CreatedAt { get; init; } = "";

    /// <summary>RFC3339</summary>
    [JsonPropertyName("updated_at")]
    public string UpdatedAt { get; init; } = "";

    [JsonPropertyName("remark")]
    public string Remark { get; init; } = "";
}

/// <summary>POST /v2/groups/join_approval_strategy 创建结果。</summary>
public sealed class GroupJoinApprovalStrategyCreated
{
    [JsonPropertyName("strategy_id")]
    public string StrategyId { get; init; } = "";

    /// <summary>on / off</summary>
    [JsonPropertyName("is_enable")]
    public string IsEnable { get; init; } = "";

    /// <summary>RFC3339</summary>
    [JsonPropertyName("expire_at")]
    public string ExpireAt { get; init; } = "";
}

/// <summary>PATCH /v2/groups/join_approval_strategy/{strategy_id} 的 group_action。</summary>
public sealed class GroupJoinApprovalGroupAction
{
    /// <summary>add / del</summary>
    [JsonPropertyName("op")]
    public string Op { get; init; } = "";

    [JsonPropertyName("group_openids")]
    public IReadOnlyList<string>? GroupOpenIds { get; init; }

    [JsonPropertyName("group_ids")]
    public IReadOnlyList<string>? GroupIds { get; init; }
}

/// <summary>PATCH 修改策略后的响应。</summary>
public sealed class GroupJoinApprovalStrategyUpdated
{
    /// <summary>on / off</summary>
    [JsonPropertyName("is_enable")]
    public string IsEnable { get; init; } = "";

    /// <summary>RFC3339</summary>
    [JsonPropertyName("expire_at")]
    public string ExpireAt { get; init; } = "";
}

/// <summary>POST …/whitelist_users 响应。</summary>
public sealed class GroupJoinApprovalWhitelistResult
{
    [JsonPropertyName("strategy_id")]
    public string StrategyId { get; init; } = "";

    /// <summary>操作后白名单号码数（估算）。</summary>
    [JsonPropertyName("whitelist_user_count")]
    public int WhitelistUserCount { get; init; }

    /// <summary>RFC3339</summary>
    [JsonPropertyName("updated_at")]
    public string UpdatedAt { get; init; } = "";
}

/// <summary>GET /v2/groups/{group_openid}/members 响应（每页最多 30）。</summary>
public sealed class GroupMemberList
{
    [JsonPropertyName("members")]
    public IReadOnlyList<GroupMemberInfo> Members { get; init; } = [];

    /// <summary>下一页游标；空串表示已到末页。</summary>
    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; init; } = "";
}

/// <summary>
/// 群成员信息（列表项 / GET …/members/{member_openid} 响应）。
/// </summary>
public sealed class GroupMemberInfo
{
    [JsonPropertyName("member_openid")]
    public string MemberOpenId { get; init; } = "";

    [JsonPropertyName("username")]
    public string Username { get; init; } = "";

    /// <summary>member / owner / admin</summary>
    [JsonPropertyName("member_role")]
    public string MemberRole { get; init; } = "";

    [JsonPropertyName("bot")]
    public bool Bot { get; init; }

    /// <summary>入群时间（RFC3339）。</summary>
    [JsonPropertyName("joined_at")]
    public string JoinedAt { get; init; } = "";

    [JsonPropertyName("union_openid")]
    public string UnionOpenId { get; init; } = "";
}

/// <summary>POST /v2/groups/{group_openid}/batch_remove_members 响应。</summary>
public sealed class GroupBatchRemoveMembersResult
{
    /// <summary>成功时为 <c>success</c>。</summary>
    [JsonPropertyName("remove_members_result")]
    public string RemoveMembersResult { get; init; } = "";

    /// <summary>拉黑失败的 openid 列表。</summary>
    [JsonPropertyName("add_to_member_blacklist_fail_openids")]
    public IReadOnlyList<string> AddToMemberBlacklistFailOpenIds { get; init; } = [];
}

/// <summary>GET /v2/groups/{group_openid}/member_blacklist 响应。</summary>
public sealed class GroupMemberBlacklist
{
    [JsonPropertyName("users")]
    public IReadOnlyList<GroupBlacklistUser> Users { get; init; } = [];

    /// <summary>下一页游标；空串表示已到末页。</summary>
    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; init; } = "";
}

public sealed class GroupBlacklistUser
{
    [JsonPropertyName("union_openid")]
    public string UnionOpenId { get; init; } = "";

    [JsonPropertyName("member_openid")]
    public string MemberOpenId { get; init; } = "";

    [JsonPropertyName("username")]
    public string Username { get; init; } = "";

    /// <summary>拉黑时间（RFC3339）。</summary>
    [JsonPropertyName("banned_at")]
    public string BannedAt { get; init; } = "";

    [JsonPropertyName("bot")]
    public bool Bot { get; init; }
}

/// <summary>POST /v2/groups/{group_openid}/member_blacklist 响应。</summary>
public sealed class GroupMemberBlacklistOpResult
{
    /// <summary>操作失败的 openid 列表。</summary>
    [JsonPropertyName("fail_openids")]
    public IReadOnlyList<string> FailOpenIds { get; init; } = [];
}
