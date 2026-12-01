namespace GBot.PluginAbstractions;

/// <summary>
/// 插件会用到的 QQ 官方错误码（写名字比记数字清楚）。
/// 文档：https://bot.q.qq.com/wiki/develop/api-v2/dev-prepare/api-call-guide.html
/// </summary>
public static class OfficialErrorCodes
{
    // ── 群消息撤回（DELETE /v2/groups/{group_openid}/messages/{message_id}）──

    /// <summary>40064004：已超出消息撤回时限（发送超过 2 分钟）。</summary>
    public const int RecallTimeout = 40064004;

    /// <summary>40064009：消息已被其他成员撤回。</summary>
    public const int RecallByOther = 40064009;

    /// <summary>40064010：消息已被本机器人撤回，无法重复操作。</summary>
    public const int RecallBySelf = 40064010;

    /// <summary>40062003：无操作权限（机器人非管理员，且不是自己发的消息）。</summary>
    public const int NoOperationPermission = 40062003;

    /// <summary>50065001：消息撤回失败，可稍后重试。</summary>
    public const int RecallRetry = 50065001;

    // ── 用户资料 ──────────────────────────────────────────

    /// <summary>40184001：用户与机器人无好友关系，无法查询资料 / 发单聊消息。</summary>
    public const int NoFriendRelation = 40184001;
}
