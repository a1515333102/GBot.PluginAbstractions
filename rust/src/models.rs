use serde::{Deserialize, Serialize};
use serde_json::Value;

/// 官方 REST / 内部调用结果（对应 C# `ApiResponse`）。
#[derive(Debug, Clone, Serialize, Deserialize)]
pub struct ApiResponse {
    pub status: String,
    pub retcode: i32,
    pub message: String,
    #[serde(default)]
    pub data: Option<Value>,
    #[serde(default)]
    pub raw_json: String,
}

impl Default for ApiResponse {
    fn default() -> Self {
        Self::fail("failed", -1)
    }
}

impl ApiResponse {
    pub fn ok(&self) -> bool {
        self.status.eq_ignore_ascii_case("ok") && self.retcode == 0
    }

    /// 撤回失败但已被其他成员撤回（40064009）。
    pub fn is_recalled_by_other(&self) -> bool {
        self.retcode == 40064009
    }

    /// 撤回失败但本机器人已撤回过（40064010）。
    pub fn is_recalled_by_self(&self) -> bool {
        self.retcode == 40064010
    }

    pub fn is_already_recalled(&self) -> bool {
        self.is_recalled_by_other() || self.is_recalled_by_self()
    }

    pub fn success(data: Option<Value>, raw: impl Into<String>) -> Self {
        Self {
            status: "ok".into(),
            retcode: 0,
            message: "ok".into(),
            data,
            raw_json: raw.into(),
        }
    }

    pub fn fail(message: impl Into<String>, retcode: i32) -> Self {
        Self {
            status: "failed".into(),
            retcode,
            message: message.into(),
            data: None,
            raw_json: String::new(),
        }
    }

    /// 由 HTTP 状态码 + 响应体构造，规则与 C# `ApiResponse.FromHttp` 一致：
    /// 2xx 且 body 中 `code != 0` 视为业务失败；非 2xx 取 body 的 `code`/`message`。
    pub fn from_http(status_code: u16, raw: &str) -> Self {
        let parsed: Option<Value> = serde_json::from_str(if raw.trim().is_empty() { "{}" } else { raw }).ok();
        let Some(root) = parsed else {
            return if (200..300).contains(&status_code) {
                Self::success(None, raw)
            } else {
                Self::fail(format!("HTTP {status_code}"), status_code as i32)
            };
        };

        let body_code = root.get("code").and_then(Value::as_i64);
        let body_msg = root.get("message").and_then(Value::as_str).map(str::to_owned);

        if (200..300).contains(&status_code) {
            if let Some(code) = body_code.filter(|c| *c != 0) {
                return Self {
                    status: "failed".into(),
                    retcode: code as i32,
                    message: body_msg.unwrap_or_default(),
                    data: Some(root),
                    raw_json: raw.to_owned(),
                };
            }
            return Self::success(Some(root), raw);
        }

        Self {
            status: "failed".into(),
            retcode: body_code.unwrap_or(status_code as i64) as i32,
            message: body_msg.unwrap_or_else(|| raw.to_owned()),
            data: Some(root),
            raw_json: raw.to_owned(),
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn from_http_ok_with_code_zero() {
        let r = ApiResponse::from_http(200, r#"{"id":"m1","code":0}"#);
        assert!(r.ok());
        assert_eq!(r.data.as_ref().unwrap()["id"], "m1");
    }

    #[test]
    fn from_http_business_error_in_2xx() {
        let r = ApiResponse::from_http(200, r#"{"code":11253,"message":"频率限制"}"#);
        assert!(!r.ok());
        assert_eq!(r.retcode, 11253);
        assert_eq!(r.message, "频率限制");
    }

    #[test]
    fn from_http_non_2xx() {
        let r = ApiResponse::from_http(500, "oops");
        assert!(!r.ok());
        assert_eq!(r.retcode, 500);
        // 非 JSON 响应体：对应 C# JsonDocument.Parse 抛异常后的兜底文案
        assert!(r.message.starts_with("HTTP 500"));

        let r2 = ApiResponse::from_http(400, r#"{"code":40054,"message":"bad request"}"#);
        assert_eq!(r2.retcode, 40054);
        assert_eq!(r2.message, "bad request");
    }

    #[test]
    fn recall_codes() {
        assert!(ApiResponse::fail("x", 40064009).is_already_recalled());
        assert!(ApiResponse::fail("x", 40064010).is_already_recalled());
        assert!(!ApiResponse::fail("x", 1500).is_already_recalled());
    }
}

/// 事件类型（对应 C# `PluginEventType`）。
#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize, Deserialize, Default)]
#[serde(rename_all = "camelCase")]
pub enum PluginEventType {
    #[default]
    Unknown = 0,
    GroupAtMessage = 1,
    C2cMessage = 2,
    GroupMessage = 3,
    FriendAdd = 10,
    FriendDel = 11,
    GroupAddRobot = 20,
    GroupDelRobot = 21,
    GroupMemberAdd = 22,
    GroupMemberRemove = 23,
    GroupJoinRequest = 24,
    Interaction = 30,
    GroupBotProactiveMsgChange = 40,
    GroupBotRecvScopeChange = 41,
    GroupBotPermissionChange = 42,
    GroupMemberRoleChange = 43,
}

/// 消息场景。
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash, Serialize, Deserialize, Default)]
#[serde(rename_all = "camelCase")]
pub enum MessageScene {
    #[default]
    Unknown = 0,
    Group = 1,
    C2c = 2,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct MentionInfo {
    #[serde(default)]
    pub open_id: String,
    #[serde(default)]
    pub username: String,
    #[serde(default)]
    pub member_nickname: String,
    #[serde(default)]
    pub member_role: String,
    #[serde(default)]
    pub is_bot: bool,
    #[serde(default)]
    pub is_you: bool,
    #[serde(default)]
    pub scope: String,
}

impl MentionInfo {
    pub fn is_at_all(&self) -> bool {
        self.scope.eq_ignore_ascii_case("all")
    }
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct BotPermissionItem {
    #[serde(default)]
    pub permission: String,
    #[serde(default)]
    pub group_authorized: bool,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct BotPermissionChangeItem {
    #[serde(default)]
    pub permission: String,
    #[serde(default)]
    pub enabled: bool,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct JoinReviewQa {
    #[serde(default)]
    pub question: String,
    #[serde(default)]
    pub answer: String,
}

/// 消息段：保留官方 JSON 的任意字段（对应 C# 的字典式 `MessageSegment`）。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
pub struct MessageSegment {
    #[serde(flatten)]
    pub fields: serde_json::Map<String, Value>,
}

impl MessageSegment {
    pub fn get(&self, key: &str) -> Option<&str> {
        self.fields.get(key).and_then(Value::as_str)
    }

    pub fn seg_type(&self) -> &str {
        self.get("type").unwrap_or("")
    }
}

/// 事件上下文（对应 C# `EventContext`）。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct EventContext {
    #[serde(default)]
    pub event_type: PluginEventType,
    #[serde(default)]
    pub event_name: String,
    #[serde(default)]
    pub robot_id: String,
    #[serde(default)]
    pub from_open_id: String,
    #[serde(default)]
    pub source_id: String,
    #[serde(default)]
    pub message_id: String,
    #[serde(default)]
    pub ref_idx: String,
    #[serde(default)]
    pub event_id: String,
    #[serde(default)]
    pub time_unix: i64,
    #[serde(default)]
    pub text: String,
    #[serde(default)]
    pub message_content: String,
    #[serde(default)]
    pub display_summary: String,
    #[serde(default)]
    pub sender_name: String,
    #[serde(default)]
    pub nickname: String,
    #[serde(default)]
    pub member_nickname: String,
    #[serde(default)]
    pub member_role: String,
    #[serde(default)]
    pub union_open_id: String,
    #[serde(default)]
    pub union_user_account: String,
    #[serde(default)]
    pub union_group_open_id: String,
    #[serde(default)]
    pub member_user_open_id: String,
    #[serde(default)]
    pub is_bot: bool,
    #[serde(default)]
    pub avatar_url: String,
    #[serde(default)]
    pub message_type: i32,
    #[serde(default)]
    pub mentions: Vec<MentionInfo>,
    #[serde(default)]
    pub message_scene_source: String,
    #[serde(default)]
    pub auth_token: String,
    #[serde(default)]
    pub interaction_type: i32,
    #[serde(default)]
    pub button_data: String,
    #[serde(default)]
    pub button_id: String,
    #[serde(default)]
    pub interaction_message_id: String,
    #[serde(default)]
    pub feature_id: String,
    #[serde(default)]
    pub feedback_option: String,
    #[serde(default)]
    pub feedback_checked: bool,
    #[serde(default)]
    pub interaction_action: String,
    #[serde(default)]
    pub authorize_opt_scene: String,
    #[serde(default)]
    pub authorize_scope: String,
    #[serde(default)]
    pub application_id: String,
    #[serde(default)]
    pub event_scene: String,
    #[serde(default)]
    pub friend_scene: i32,
    #[serde(default)]
    pub scene_param: String,
    #[serde(default)]
    pub short_code: String,
    #[serde(default)]
    pub review_qa_list: Vec<JoinReviewQa>,
    #[serde(default)]
    pub operator_open_id: String,
    #[serde(default)]
    pub bot_open_id: String,
    #[serde(default)]
    pub allow_proactive_msg: Option<bool>,
    #[serde(default)]
    pub previous_allow_proactive_msg: Option<bool>,
    #[serde(default)]
    pub recv_msg_setting: String,
    #[serde(default)]
    pub previous_recv_msg_setting: String,
    #[serde(default)]
    pub previous_member_role: String,
    /// 机器人管理员权限快照（GROUP_MEMBER_ROLE_CHANGE / GROUP_BOT_PERMISSION_CHANGE 等）。
    #[serde(default)]
    pub admin_permissions: Vec<BotPermissionItem>,
    /// 本次权限变更项（仅 GROUP_BOT_PERMISSION_CHANGE 有值）。
    #[serde(default)]
    pub permission_changes: Vec<BotPermissionChangeItem>,
    #[serde(default)]
    pub raw_json: String,
    #[serde(default)]
    pub block_event: bool,
    #[serde(default)]
    pub scene: MessageScene,
    #[serde(default)]
    pub segments: Vec<MessageSegment>,
}

impl EventContext {
    /// 展示用昵称：群名片优先，其次 QQ 昵称，都空返回空串（不回退 openid）。
    pub fn display_nickname(&self) -> &str {
        if !self.member_nickname.trim().is_empty() {
            &self.member_nickname
        } else if !self.nickname.trim().is_empty() {
            &self.nickname
        } else {
            ""
        }
    }

    pub fn sender_display(&self) -> &str {
        if !self.member_nickname.trim().is_empty() {
            &self.member_nickname
        } else if !self.nickname.trim().is_empty() {
            &self.nickname
        } else if !self.sender_name.trim().is_empty() {
            &self.sender_name
        } else if !self.from_open_id.trim().is_empty() {
            &self.from_open_id
        } else {
            "未知"
        }
    }

    pub fn mentions_all(&self) -> bool {
        self.mentions.iter().any(MentionInfo::is_at_all)
    }

    /// 被 @ 成员 openid 列表。
    pub fn mention_open_ids(&self, include_bots: bool, include_self: bool) -> Vec<String> {
        self.mentions
            .iter()
            .filter(|m| !m.open_id.trim().is_empty())
            .filter(|m| include_self || !m.is_you)
            .filter(|m| include_bots || !m.is_bot || m.is_you)
            .map(|m| m.open_id.clone())
            .collect()
    }

    /// 本条消息中第一张图片的 URL。
    pub fn first_image_url(&self) -> Option<String> {
        self.segments
            .iter()
            .find(|s| s.seg_type().eq_ignore_ascii_case("image"))
            .and_then(|s| s.get("url"))
            .map(str::trim)
            .filter(|u| !u.is_empty())
            .map(str::to_owned)
    }
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct PluginInfo {
    pub id: String,
    pub name: String,
    pub version: String,
    pub author: String,
    #[serde(default)]
    pub description: String,
    #[serde(default)]
    pub homepage: String,
}

#[cfg(test)]
mod model_tests {
    use super::*;

    #[test]
    fn event_context_roundtrip_defaults() {
        let ctx: EventContext = serde_json::from_str(r#"{"eventType":"groupAtMessage","robotId":"r1","text":"hi"}"#).unwrap();
        assert_eq!(ctx.event_type, PluginEventType::GroupAtMessage);
        assert_eq!(ctx.robot_id, "r1");
        assert_eq!(ctx.scene, MessageScene::Unknown);
        let back = serde_json::to_value(&ctx).unwrap();
        assert_eq!(back["eventType"], "groupAtMessage");
    }

    #[test]
    fn nickname_precedence() {
        let mut ctx = EventContext::default();
        ctx.nickname = "QQ昵称".into();
        assert_eq!(ctx.display_nickname(), "QQ昵称");
        ctx.member_nickname = "群名片".into();
        assert_eq!(ctx.display_nickname(), "群名片");
        assert_eq!(ctx.sender_display(), "群名片");
    }

    #[test]
    fn first_image_url_from_segments() {
        let ctx: EventContext = serde_json::from_str(
            r#"{"segments":[{"type":"text","text":"x"},{"type":"image","url":" https://a/b.png "}]}"#,
        )
        .unwrap();
        assert_eq!(ctx.first_image_url().as_deref(), Some("https://a/b.png"));
    }
}
