#![allow(unused_variables)]
//! 插件契约（对应 C# `GBot.PluginAbstractions`，契约 1.12.0）。
//!
//! 设计要点：
//! - 纯 Rust 类型用于宿主与原生插件共享（`BotPlugin` trait）；
//! - 跨 DLL 边界只走 C ABI + UTF-8 JSON 字符串（`abi` 模块），不跨边界传 Rust 类型，
//!   因此插件可用任意 Rust 版本编译（只要 `abi_version` 匹配）。

pub mod abi;
pub mod group_models;
pub mod media_models;
pub mod menu_panel_models;
pub mod models;
pub mod user_models;

pub use group_models::*;
pub use media_models::*;
pub use menu_panel_models::*;
pub use models::*;
pub use user_models::*;

/// 契约 ABI 版本。宿主与插件主版本必须一致。
pub const ABI_MAJOR: u32 = 1;
pub const ABI_MINOR: u32 = 13;
pub const ABI_PATCH: u32 = 0;
pub const ABI_VERSION: u32 = ABI_MAJOR * 10_000 + ABI_MINOR * 100 + ABI_PATCH;

pub fn version_string() -> String {
    format!("{ABI_MAJOR}.{ABI_MINOR}.{ABI_PATCH}")
}

/// 宿主内的插件实例接口。返回码：0 = 继续传播，1 = 阻止后续插件。
pub trait BotPlugin: Send + Sync {
    fn info(&self) -> PluginInfo;
    fn on_load(&mut self) -> bool {
        true
    }
    fn on_enable(&mut self) -> bool {
        true
    }
    fn on_disable(&mut self) -> bool {
        true
    }
    fn on_unload(&mut self) -> bool {
        true
    }
    fn on_event(&mut self, ctx: &mut EventContext) -> i32;
    /// 设置面板 JSON schema；`None` 表示插件无设置项。
    fn settings(&self) -> Option<serde_json::Value> {
        None
    }
    /// 应用设置（`values` 为 `{key: value}`）；返回保存结果提示。
    fn apply_settings(&mut self, _values: &serde_json::Value) -> Result<String, String> {
        Ok("已保存".into())
    }
}

/// 宿主提供给插件的 API。所有方法都对应 C# `IPluginApi` 的一个子集，
/// 后续按 `docs/rust-rewrite-roadmap.md` 的迁移清单逐批补齐。
pub trait HostApi: Send + Sync {
    /// 通用 REST：相对路径如 `/v2/groups/{id}/messages`。
    fn call_api(&self, robot_id: &str, method: &str, path: &str, body: Option<serde_json::Value>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }

    /// 按事件场景回复文本（群聊回群，单聊回私聊）。
    fn reply(&self, ctx: &EventContext, message: &str) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }

    fn send_group_message(&self, robot_id: &str, group_open_id: &str, message: &str, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }

    fn send_private_message(&self, robot_id: &str, user_open_id: &str, message: &str, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }

    /// 按事件场景回复 Markdown（可附 keyboard）。
    fn reply_markdown(&self, ctx: &EventContext, markdown: &str, keyboard: Option<serde_json::Value>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }

    /// 群自定义 payload（自动补 msg_seq / msg_id / event_id）。
    fn send_group_payload(&self, _robot_id: &str, _group_open_id: &str, _body: serde_json::Value) -> ApiResponse {
        ApiResponse::fail("宿主未实现 send_group_payload", 1500)
    }

    /// 私聊自定义 payload（自动补 msg_seq / msg_id / event_id）。
    fn send_private_payload(&self, _robot_id: &str, _user_open_id: &str, _body: serde_json::Value) -> ApiResponse {
        ApiResponse::fail("宿主未实现 send_private_payload", 1500)
    }

    // ── 消息扩展（对应 C# IPluginApi 其余发送类方法） ──
    fn send_group_markdown(&self, robot_id: &str, group_open_id: &str, markdown: &str, msg_id: Option<&str>, keyboard: Option<serde_json::Value>, force_verify: bool) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_private_markdown(&self, robot_id: &str, user_open_id: &str, markdown: &str, msg_id: Option<&str>, keyboard: Option<serde_json::Value>, force_verify: bool) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_group_ark(&self, robot_id: &str, group_open_id: &str, ark: serde_json::Value, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_private_ark(&self, robot_id: &str, user_open_id: &str, ark: serde_json::Value, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_group_embed(&self, robot_id: &str, group_open_id: &str, embed: serde_json::Value, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_private_embed(&self, robot_id: &str, user_open_id: &str, embed: serde_json::Value, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_group_card(&self, robot_id: &str, group_open_id: &str, card: serde_json::Value, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_private_card(&self, robot_id: &str, user_open_id: &str, card: serde_json::Value, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn reply_card(&self, ctx: &EventContext, card: serde_json::Value) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    #[allow(clippy::too_many_arguments)]
    fn upload_group_media(&self, robot_id: &str, group_open_id: &str, file_type: i32, url: Option<&str>, file_data_base64: Option<&str>, srv_send_msg: bool, file_name: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    #[allow(clippy::too_many_arguments)]
    fn upload_private_media(&self, robot_id: &str, user_open_id: &str, file_type: i32, url: Option<&str>, file_data_base64: Option<&str>, srv_send_msg: bool, file_name: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_group_media(&self, robot_id: &str, group_open_id: &str, file_info: &str, caption: Option<&str>, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_private_media(&self, robot_id: &str, user_open_id: &str, file_info: &str, caption: Option<&str>, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_group_media_by_url(&self, robot_id: &str, group_open_id: &str, file_type: i32, url: &str, caption: Option<&str>, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_private_media_by_url(&self, robot_id: &str, user_open_id: &str, file_type: i32, url: &str, caption: Option<&str>, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_input_notify(&self, robot_id: &str, user_open_id: &str, msg_id: &str, input_seconds: i32) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn send_private_stream(&self, robot_id: &str, user_open_id: &str, markdown: &str, state: i32, stream_id: Option<&str>, index: i32, msg_id: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn recall_group_message(&self, robot_id: &str, group_open_id: &str, message_id: &str) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn recall_private_message(&self, robot_id: &str, user_open_id: &str, message_id: &str) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_user_info(&self, robot_id: &str, user_open_id: &str) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_group_info(&self, robot_id: &str, group_open_id: &str) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_group_bot_state(&self, robot_id: &str, group_open_id: &str) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_group_announcements(&self, robot_id: &str, group_open_id: &str, cursor: Option<&str>, limit: Option<i32>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_group_join_request_list(&self, robot_id: &str, group_open_id: &str, cursor: Option<&str>, limit: Option<i32>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    #[allow(clippy::too_many_arguments)]
    fn approve_group_join_request(&self, robot_id: &str, group_open_id: &str, member_open_id: &str, op: &str, join_request_id: Option<&str>, reject_reason: Option<&str>, add_to_member_blacklist: bool) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn set_group_member_mute(&self, robot_id: &str, group_open_id: &str, members: serde_json::Value) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_group_members(&self, robot_id: &str, group_open_id: &str, cursor: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_group_member(&self, robot_id: &str, group_open_id: &str, member_open_id: &str) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_group_restrict_chat_setting(&self, robot_id: &str, group_open_id: &str) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn recognize_image(&self, image_url: &str, endpoint: Option<&str>) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }

    // ── 长尾接口（素材图 / 菜单 / 面板 / 审批策略 / 黑名单 / 批量移除 / 网关查询） ──
    fn prepare_media_image(&self, robot_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn complete_media_image(&self, robot_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn list_media_images(&self, robot_id: &str, query: Option<&str>) -> ApiResponse { let _ = (robot_id, query); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn delete_media_image(&self, robot_id: &str, id: &str) -> ApiResponse { let _ = (robot_id, id); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_global_menu(&self, robot_id: &str) -> ApiResponse { let _ = robot_id; ApiResponse::fail("宿主未实现该接口", 1500) }
    fn update_global_menu(&self, robot_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_command_panels(&self, robot_id: &str, query: Option<&str>) -> ApiResponse { let _ = (robot_id, query); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn create_command_panel(&self, robot_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_command_panel(&self, robot_id: &str, panel_id: &str) -> ApiResponse { let _ = (robot_id, panel_id); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn update_command_panel(&self, robot_id: &str, panel_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, panel_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn delete_command_panel(&self, robot_id: &str, panel_id: &str) -> ApiResponse { let _ = (robot_id, panel_id); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn update_command_panel_targets(&self, robot_id: &str, panel_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, panel_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_join_approval_strategies(&self, robot_id: &str, query: Option<&str>) -> ApiResponse { let _ = (robot_id, query); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn create_join_approval_strategy(&self, robot_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn update_join_approval_strategy(&self, robot_id: &str, strategy_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, strategy_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn delete_join_approval_strategy(&self, robot_id: &str, strategy_id: &str) -> ApiResponse { let _ = (robot_id, strategy_id); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn execute_join_approval_strategy(&self, robot_id: &str, strategy_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, strategy_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn update_join_approval_whitelist(&self, robot_id: &str, strategy_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, strategy_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn get_group_member_blacklist(&self, robot_id: &str, group_open_id: &str, query: Option<&str>) -> ApiResponse { let _ = (robot_id, group_open_id, query); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn update_group_member_blacklist(&self, robot_id: &str, group_open_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, group_open_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn batch_remove_group_members(&self, robot_id: &str, group_open_id: &str, body: serde_json::Value) -> ApiResponse { let _ = (robot_id, group_open_id, body); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn is_gateway_ready(&self, robot_id: &str) -> bool { let _ = robot_id; false }
    fn get_gateway_traffic(&self, robot_id: &str) -> ApiResponse { let _ = robot_id; ApiResponse::fail("宿主未实现该接口", 1500) }
    fn list_robots(&self) -> ApiResponse { ApiResponse::fail("宿主未实现该接口", 1500) }
    fn log(&self, level: &str, message: &str) { let _ = (level, message); }

    // ── 群成员角色缓存（宿主维护） ──
    fn remember_group_member_role(&self, robot_id: &str, group_open_id: &str, member_open_id: &str, member_role: &str) { let _ = (robot_id, group_open_id, member_open_id, member_role); }
    fn get_group_member_role(&self, robot_id: &str, group_open_id: &str, member_open_id: &str) -> String { let _ = (robot_id, group_open_id, member_open_id); String::new() }
    fn is_group_owner_or_admin(&self, robot_id: &str, group_open_id: &str, member_open_id: &str) -> bool { let _ = (robot_id, group_open_id, member_open_id); false }

    // ── 素材图片上传（Markdown 预上传图片，对应 C# UploadMediaImage*） ──
    fn upload_media_image(&self, robot_id: &str, file_name: &str, content: &[u8], content_type: Option<&str>) -> ApiResponse { let _ = (robot_id, file_name, content, content_type); ApiResponse::fail("宿主未实现该接口", 1500) }
    fn upload_media_image_from_url(&self, robot_id: &str, image_url: &str, file_name: Option<&str>, content_type: Option<&str>) -> ApiResponse { let _ = (robot_id, image_url, file_name, content_type); ApiResponse::fail("宿主未实现该接口", 1500) }
}

/// 事件回复辅助（对应 C# `EventContext` 的 ReplyAsync / ReplyMarkdownAsync / ReplyCardAsync /
/// ReplyMediaByUrlAsync / NotifyTypingAsync / RecognizeFirstImageAsync）。
/// Rust 侧没有内嵌 `Api` 字段（`EventContext` 需可序列化跨 ABI），改为显式传入宿主 API。
impl EventContext {
    /// 按场景回复文本（群聊回群 / 单聊回私聊）。
    pub fn reply(&self, api: &dyn HostApi, message: &str) -> ApiResponse {
        api.reply(self, message)
    }

    /// 按场景回复 Markdown（可附 keyboard）。
    pub fn reply_markdown(&self, api: &dyn HostApi, markdown: &str, keyboard: Option<serde_json::Value>) -> ApiResponse {
        api.reply_markdown(self, markdown, keyboard)
    }

    /// 按场景回复图文卡片（msg_type=8）。
    pub fn reply_card(&self, api: &dyn HostApi, card: serde_json::Value) -> ApiResponse {
        api.reply_card(self, card)
    }

    /// 按场景上传 URL 并回复富媒体（file_type：1 图片 / 2 视频 / 3 语音 / 4 文件）。
    pub fn reply_media_by_url(&self, api: &dyn HostApi, file_type: i32, url: &str, caption: Option<&str>) -> ApiResponse {
        match self.scene {
            MessageScene::Group => api.send_group_media_by_url(&self.robot_id, &self.source_id, file_type, url, caption, Some(&self.message_id)),
            MessageScene::C2c => api.send_private_media_by_url(&self.robot_id, &self.from_open_id, file_type, url, caption, Some(&self.message_id)),
            MessageScene::Unknown => ApiResponse::fail("无法回复：未知场景", 1500),
        }
    }

    /// 私聊「正在输入」（仅 C2C）。
    pub fn notify_typing(&self, api: &dyn HostApi, input_seconds: i32) -> ApiResponse {
        if self.scene == MessageScene::C2c {
            api.send_input_notify(&self.robot_id, &self.from_open_id, &self.message_id, input_seconds)
        } else {
            ApiResponse::fail("正在输入仅支持私聊", 1500)
        }
    }

    /// 识别本条消息第一张图的文字（见 `HostApi::recognize_image`）。
    pub fn recognize_first_image(&self, api: &dyn HostApi, endpoint: Option<&str>) -> ApiResponse {
        match self.first_image_url() {
            Some(url) => api.recognize_image(&url, endpoint),
            None => ApiResponse::fail("消息中无图片", 1500),
        }
    }
}
