//! 群相关契约模型（对应 C# `GroupModels.cs`，29 个类型）。
//! 字段名与官方 JSON 保持一致（snake_case），全部 `#[serde(default)]` 以便缺字段容错。

use serde::{Deserialize, Serialize};
use serde_json::Value;

use crate::models::ApiResponse;

fn unwrap_data(root: &Value) -> &Value {
    if root.is_object() && root.get("data").map(|d| d.is_object()).unwrap_or(false) {
        // 仅当顶层不含业务键时下钻一层 data
        let top_has_biz = root.get("announces").is_some()
            || root.get("list").is_some()
            || root.get("members").is_some()
            || root.get("strategies").is_some()
            || root.get("users").is_some()
            || root.get("group_openid").is_some()
            || root.get("member_openid").is_some();
        if !top_has_biz {
            return &root["data"];
        }
    }
    root
}

fn parse_response<T: for<'de> Deserialize<'de>>(response: Option<&ApiResponse>) -> Option<T> {
    let response = response?;
    if !response.ok() {
        return None;
    }
    if let Some(data) = response.data.as_ref() {
        if data.is_object() {
            if let Ok(v) = serde_json::from_value::<T>(unwrap_data(data).clone()) {
                return Some(v);
            }
        }
    }
    if !response.raw_json.trim().is_empty() {
        if let Ok(root) = serde_json::from_str::<Value>(&response.raw_json) {
            if let Ok(v) = serde_json::from_value::<T>(unwrap_data(&root).clone()) {
                return Some(v);
            }
        }
    }
    None
}

/// `GET /v2/groups/{group_openid}/info` 响应。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupInfo {
    pub group_openid: String,
    pub group_name: String,
    pub group_finger_memo: String,
    pub group_class_text: String,
    pub group_tags: Vec<String>,
    pub group_member_num: i32,
    pub union_group_openid: String,
    pub owner_openid: String,
    pub owner_union_openid: String,
}

/// `GET /v2/groups/{group_openid}/bot_state` 响应。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupBotState {
    pub member_openid: String,
    pub joined_at: String,
    pub allow_proactive_msg: bool,
    pub recv_msg_setting: String,
    pub member_role: String,
    pub admin_permissions: Vec<crate::models::BotPermissionItem>,
}

/// 群公告 / 入群须知。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupAnnouncement {
    pub content: String,
    pub publish_time: String,
    pub pinned: bool,
    pub publisher_openid: String,
    pub publisher_name: String,
    pub read_count: i32,
    pub images: Vec<String>,
    #[serde(rename = "type")]
    pub kind: String,
}

impl GroupAnnouncement {
    pub fn is_instruction(&self) -> bool {
        self.kind.eq_ignore_ascii_case("instruction")
    }
}

/// `GET /v2/groups/{group_openid}/announces` 响应。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupAnnouncementList {
    pub announces: Vec<GroupAnnouncement>,
    pub next_cursor: String,
}

impl GroupAnnouncementList {
    pub fn from_response(response: Option<&ApiResponse>) -> Option<Self> {
        parse_response(response)
    }
}

/// `GROUP_JOIN_REQUEST` 事件体。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinRequest {
    pub group_openid: String,
    pub join_request_id: String,
    pub risk_tips: String,
    pub union_openid: String,
    pub member_openid: String,
    pub username: String,
    pub apply_at: String,
    pub apply_source: String,
    pub invited_by: String,
    pub bot: bool,
    pub verify_info: Option<GroupJoinVerifyInfo>,
    pub auto_approved: Option<GroupJoinAutoApproved>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinVerifyInfo {
    pub method: String,
    pub verify_message: String,
    pub review_qa_list: Vec<GroupJoinReviewQa>,
}

pub type GroupJoinReviewQa = crate::models::JoinReviewQa;

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinAutoApproved {
    pub strategy_id: String,
}

/// `GET /v2/groups/{group_openid}/join_request_list` 响应。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinRequestList {
    pub list: Vec<GroupJoinRequest>,
    pub next_cursor: String,
}

impl GroupJoinRequestList {
    pub fn from_response(response: Option<&ApiResponse>) -> Option<Self> {
        parse_response(response)
    }
}

/// `GET /v2/groups/{group_openid}/restrict_chat_setting` 响应。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupRestrictChatSetting {
    pub global_rule: Option<GroupGlobalMuteRule>,
    pub members: Vec<GroupMemberMuteState>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupGlobalMuteRule {
    pub mode: String,
    pub schedule_rules: Vec<GroupMuteScheduleRule>,
    pub recurring_rules: Vec<GroupMuteRecurringRule>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupMuteScheduleRule {
    pub task_id: String,
    pub start_at: String,
    pub end_at: String,
    pub enabled: bool,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupMuteRecurringRule {
    pub task_id: String,
    pub weekdays: Vec<i32>,
    pub start_time: String,
    pub end_time: String,
    pub enabled: bool,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupMemberMuteState {
    pub member_openid: String,
    pub mute_expire_at: String,
    pub username: String,
    pub union_openid: String,
}

/// `POST /v2/groups/{group_openid}/restrict_chat_setting` 请求项。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupSetMemberMuteState {
    /// add / update / del
    pub op: String,
    pub member_openid: String,
    pub mute_expire_at: Option<String>,
}

/// `GET /v2/groups/join_approval_strategy` 响应。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinApprovalStrategyList {
    pub strategies: Vec<GroupJoinApprovalStrategy>,
    pub next_cursor: String,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinApprovalStrategy {
    pub strategy_id: String,
    pub group_openids: Vec<String>,
    pub group_ids: Vec<String>,
    pub whitelist_user_count: i32,
    pub is_enable: String,
    pub expire_at: String,
    pub created_at: String,
    pub updated_at: String,
    pub remark: String,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinApprovalStrategyCreated {
    pub strategy_id: String,
    pub is_enable: String,
    pub expire_at: String,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinApprovalGroupAction {
    pub op: String,
    pub group_openids: Option<Vec<String>>,
    pub group_ids: Option<Vec<String>>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinApprovalStrategyUpdated {
    pub is_enable: String,
    pub expire_at: String,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupJoinApprovalWhitelistResult {
    pub strategy_id: String,
    pub whitelist_user_count: i32,
    pub updated_at: String,
}

/// `GET /v2/groups/{group_openid}/members` 响应。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupMemberList {
    pub members: Vec<GroupMemberInfo>,
    pub next_cursor: String,
}

impl GroupMemberList {
    pub fn from_response(response: Option<&ApiResponse>) -> Option<Self> {
        parse_response(response)
    }
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupMemberInfo {
    pub member_openid: String,
    pub username: String,
    pub member_role: String,
    pub bot: bool,
    pub joined_at: String,
    pub union_openid: String,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupBatchRemoveMembersResult {
    pub remove_members_result: String,
    pub add_to_member_blacklist_fail_openids: Vec<String>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupMemberBlacklist {
    pub users: Vec<GroupBlacklistUser>,
    pub next_cursor: String,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupBlacklistUser {
    pub union_openid: String,
    pub member_openid: String,
    pub username: String,
    pub banned_at: String,
    pub bot: bool,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct GroupMemberBlacklistOpResult {
    pub fail_openids: Vec<String>,
}

#[cfg(test)]
mod tests {
    use super::*;
    use serde_json::json;

    #[test]
    fn parse_group_models_from_response() {
        let resp = ApiResponse::success(Some(json!({"announces": [{"content": "c", "type": "instruction", "pinned": false}], "next_cursor": ""})), "");
        let list = GroupAnnouncementList::from_response(Some(&resp)).unwrap();
        assert_eq!(list.announces.len(), 1);
        assert!(list.announces[0].is_instruction());
        // 包一层 data 的兼容
        let resp2 = ApiResponse::success(Some(json!({"data": {"members": [{"member_openid": "M1", "member_role": "admin"}], "next_cursor": "n"}})), "");
        let members = GroupMemberList::from_response(Some(&resp2)).unwrap();
        assert_eq!(members.members[0].member_openid, "M1");
        assert_eq!(members.next_cursor, "n");
        // 失败响应返回 None
        assert!(GroupMemberList::from_response(Some(&ApiResponse::fail("x", 1))).is_none());
    }
}
