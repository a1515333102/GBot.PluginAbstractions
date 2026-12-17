//! 用户 / 在线机器人 / 网关流量 / 错误码模型
//! （对应 C# `UserModels.cs`、`OnlineRobotInfo.cs`、`GatewayTrafficInfo.cs`、`OfficialErrorCodes.cs`）。

use serde::{Deserialize, Serialize};
use serde_json::Value;

use crate::models::ApiResponse;

/// `GET /v2/users/{user_openid}/info` 响应。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotUserInfo {
    pub union_openid: String,
    pub username: String,
    pub avatar: String,
    /// 缺省视为允许主动推送（C# 默认 true）。
    #[serde(default = "default_true")]
    pub allow_proactive_msg: bool,
}

fn default_true() -> bool {
    true
}

impl BotUserInfo {
    pub fn from_response(response: Option<&ApiResponse>) -> Option<Self> {
        let response = response?;
        if !response.ok() {
            return None;
        }
        if let Some(Value::Object(root)) = response.data.as_ref() {
            let target = if !root.contains_key("username") {
                match root.get("data") {
                    Some(Value::Object(inner)) => inner,
                    _ => root,
                }
            } else {
                root
            };
            if let Ok(v) = serde_json::from_value::<Self>(Value::Object(target.clone())) {
                return Some(v);
            }
        }
        if !response.raw_json.trim().is_empty() {
            if let Ok(Value::Object(root)) = serde_json::from_str::<Value>(&response.raw_json) {
                let target = if !root.contains_key("username") {
                    match root.get("data") {
                        Some(Value::Object(inner)) => inner,
                        _ => &root,
                    }
                } else {
                    &root
                };
                if let Ok(v) = serde_json::from_value::<Self>(Value::Object(target.clone())) {
                    return Some(v);
                }
            }
        }
        None
    }
}

/// 宿主已配置/会话中的机器人（对应 C# `OnlineRobotInfo`）。
#[derive(Debug, Clone, Default, PartialEq, Eq, Serialize, Deserialize)]
#[serde(default, rename_all = "camelCase")]
pub struct OnlineRobotInfo {
    pub app_id: String,
    pub display_name: String,
    pub avatar_url: Option<String>,
    pub is_connected: bool,
}

/// 网关会话收发统计（对应 C# `GatewayTrafficInfo`）。
#[derive(Debug, Clone, Default, PartialEq, Eq, Serialize, Deserialize)]
#[serde(default, rename_all = "camelCase")]
pub struct GatewayTrafficInfo {
    pub sent: i64,
    pub received: i64,
    pub connected_at: Option<i64>,
}

/// QQ 官方错误码（对应 C# `OfficialErrorCodes`）。
pub mod official_error_codes {
    /// 40064004：已超出消息撤回时限（发送超过 2 分钟）。
    pub const RECALL_TIMEOUT: i32 = 40064004;
    /// 40064009：消息已被其他成员撤回。
    pub const RECALL_BY_OTHER: i32 = 40064009;
    /// 40064010：消息已被本机器人撤回。
    pub const RECALL_BY_SELF: i32 = 40064010;
    /// 40062003：无操作权限。
    pub const NO_OPERATION_PERMISSION: i32 = 40062003;
    /// 50065001：消息撤回失败，可稍后重试。
    pub const RECALL_RETRY: i32 = 50065001;
    /// 40184001：用户与机器人无好友关系。
    pub const NO_FRIEND_RELATION: i32 = 40184001;
}

#[cfg(test)]
mod tests {
    use super::*;
    use serde_json::json;

    #[test]
    fn parse_user_info() {
        let resp = ApiResponse::success(Some(json!({"union_openid": "U", "username": "张三", "avatar": "https://a", "allow_proactive_msg": false})), "");
        let info = BotUserInfo::from_response(Some(&resp)).unwrap();
        assert_eq!(info.username, "张三");
        assert!(!info.allow_proactive_msg);
        let resp2 = ApiResponse::success(Some(json!({"data": {"username": "李四"}})), "");
        assert_eq!(BotUserInfo::from_response(Some(&resp2)).unwrap().username, "李四");
        assert!(BotUserInfo::from_response(Some(&ApiResponse::fail("x", 1))).is_none());
    }
}
