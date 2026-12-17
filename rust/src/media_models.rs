//! 富媒体/素材图模型（对应 C# `MediaFileType.cs`、`MediaImage.cs`、`MessageCard.cs`）。

use serde::{Deserialize, Serialize};
use serde_json::{json, Value};

use crate::models::ApiResponse;

// ── MediaFileType / 常量 ──

#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize, Deserialize)]
#[repr(i32)]
pub enum MediaFileType {
    Image = 1,
    Video = 2,
    Voice = 3,
    File = 4,
}

impl MediaFileType {
    pub fn as_i32(self) -> i32 {
        self as i32
    }
}

/// C2C 流式消息 state。
pub mod stream_states {
    pub const STREAMING: i32 = 1;
    pub const DONE: i32 = 10;
}

/// 官方消息 `msg_type`。
pub mod official_msg_types {
    pub const TEXT: i32 = 0;
    pub const MARKDOWN: i32 = 2;
    pub const ARK: i32 = 3;
    pub const EMBED: i32 = 4;
    pub const INPUT_NOTIFY: i32 = 6;
    pub const MEDIA: i32 = 7;
    pub const CARD: i32 = 8;
}

// ── 素材图限制与 MIME ──

pub struct MediaImageLimits;

impl MediaImageLimits {
    pub const MAX_BYTES: usize = 10 * 1024 * 1024;
    pub const MAX_COUNT_PER_ROBOT: usize = 100;
    pub const UPLOAD_TASK_HOURS: i32 = 4;
    pub const DEFAULT_TTL_SECONDS: i64 = 90 * 24 * 60 * 60;
}

pub struct MediaImageContentTypes;

impl MediaImageContentTypes {
    pub const PNG: &'static str = "image/png";
    pub const JPEG: &'static str = "image/jpeg";
    pub const GIF: &'static str = "image/gif";
    pub const WEBP: &'static str = "image/webp";

    pub fn normalize(content_type: &str) -> String {
        let mut v = content_type.trim().to_ascii_lowercase();
        if let Some(idx) = v.find(';') {
            v = v[..idx].trim().to_string();
        }
        if v == "image/jpg" { Self::JPEG.to_string() } else { v }
    }

    pub fn is_supported(content_type: &str) -> bool {
        matches!(Self::normalize(content_type).as_str(), Self::PNG | Self::JPEG | Self::GIF | Self::WEBP)
    }

    pub fn from_file_name(file_name: &str) -> Option<&'static str> {
        let name = file_name.trim().to_ascii_lowercase();
        let base = name.rsplit(['/', '\\']).next().unwrap_or(&name);
        let (_, ext) = base.rsplit_once('.')?;
        match ext {
            "png" => Some(Self::PNG),
            "jpg" | "jpeg" => Some(Self::JPEG),
            "gif" => Some(Self::GIF),
            "webp" => Some(Self::WEBP),
            _ => None,
        }
    }

    pub fn matches_file_name(file_name: &str, content_type: &str) -> bool {
        matches!(Self::from_file_name(file_name), Some(expected) if expected == Self::normalize(content_type))
    }
}

/// `POST /v2/media-images/complete` 响应：素材图片引用。
#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct MediaImageRef {
    pub image_id: String,
    pub url: String,
    pub ttl: i64,
    pub preview_url: String,
}

impl MediaImageRef {
    pub fn from_response(response: Option<&ApiResponse>) -> Option<Self> {
        let response = response?;
        let data = response.data.as_ref()?;
        serde_json::from_value(data.clone()).ok()
    }

    /// 拼一段 Markdown 图片（宽高可选）。
    pub fn to_markdown(&self, alt: Option<&str>, width_px: i32, height_px: i32) -> String {
        let size = if width_px > 0 && height_px > 0 {
            format!(" #{width_px}px #{height_px}px")
        } else if width_px > 0 {
            format!(" #{width_px}px")
        } else {
            String::new()
        };
        format!("![{}{}]({})", alt.unwrap_or(""), size, self.url)
    }
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct MediaImageInfo {
    pub image_id: String,
    pub url: String,
    pub file_name: String,
    pub preview_url: String,
    pub created_at: i64,
    pub expires_at: i64,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct MediaImageList {
    pub images: Vec<MediaImageInfo>,
    pub next_cursor: String,
    pub total: i64,
}

impl MediaImageList {
    pub fn from_response(response: Option<&ApiResponse>) -> Option<Self> {
        let response = response?;
        let data = response.data.as_ref()?;
        serde_json::from_value(data.clone()).ok()
    }
}

// ── 图文卡片 MessageCard（msg_type=8，card.type=tuwen）──

pub mod message_card_types {
    pub const TUWEN: &str = "tuwen";
}

#[derive(Debug, Clone, Serialize, Deserialize)]
pub struct MessageCard {
    #[serde(rename = "type", default = "default_card_type")]
    pub kind: String,
    #[serde(default)]
    pub content: serde_json::Map<String, Value>,
}

fn default_card_type() -> String {
    message_card_types::TUWEN.to_string()
}

impl Default for MessageCard {
    fn default() -> Self {
        Self { kind: default_card_type(), content: serde_json::Map::new() }
    }
}

impl MessageCard {
    pub const TITLE_MAX_LENGTH: usize = 50;
    pub const DESCRIPTION_MAX_LENGTH: usize = 200;
    pub const URL_MAX_LENGTH: usize = 1024;

    /// 图文卡片（点击跳转 url，封面 pic_url）。
    pub fn tuwen(title: &str, description: &str, url: &str, pic_url: &str) -> Self {
        let mut content = serde_json::Map::new();
        content.insert("title".into(), json!(title));
        content.insert("description".into(), json!(description));
        content.insert("url".into(), json!(url));
        content.insert("pic_url".into(), json!(pic_url));
        Self { kind: message_card_types::TUWEN.to_string(), content }
    }

    fn read_string(&self, key: &str) -> String {
        match self.content.get(key) {
            Some(Value::String(s)) => s.trim().to_string(),
            Some(Value::Null) | None => String::new(),
            Some(other) => other.to_string().trim_matches('"').trim().to_string(),
        }
    }

    fn validate_https_url(url: &str, field: &str) -> Result<(), String> {
        if url.is_empty() {
            return Err(format!("图文卡片 {field} 不能为空"));
        }
        if url.chars().count() > Self::URL_MAX_LENGTH {
            return Err(format!("图文卡片 {field} 超过 {} 字符（当前 {}）", Self::URL_MAX_LENGTH, url.chars().count()));
        }
        if !url.to_ascii_lowercase().starts_with("https://") {
            return Err(format!("图文卡片 {field} 必须是 https 链接：{url}"));
        }
        Ok(())
    }

    /// 按官方限制校验（对应 C# `TryValidate`）。
    pub fn validate(&self) -> Result<(), String> {
        if self.kind.trim().is_empty() {
            return Err("card.type 为空".into());
        }
        if !self.kind.eq_ignore_ascii_case(message_card_types::TUWEN) {
            return Err(format!("暂不支持的 card.type：{}（当前仅支持 tuwen）", self.kind));
        }
        let title = self.read_string("title");
        if title.is_empty() {
            return Err("图文卡片 title 不能为空".into());
        }
        if title.chars().count() > Self::TITLE_MAX_LENGTH {
            return Err(format!("图文卡片 title 超过 {} 字符（当前 {}）", Self::TITLE_MAX_LENGTH, title.chars().count()));
        }
        let desc = self.read_string("description");
        if desc.chars().count() > Self::DESCRIPTION_MAX_LENGTH {
            return Err(format!("图文卡片 description 超过 {} 字符（当前 {}）", Self::DESCRIPTION_MAX_LENGTH, desc.chars().count()));
        }
        Self::validate_https_url(&self.read_string("url"), "url")?;
        Self::validate_https_url(&self.read_string("pic_url"), "pic_url")?;
        Ok(())
    }

    /// 转为官方请求体里的 `card` 对象：`{"type":"tuwen","content":{...}}`。
    pub fn to_payload(&self) -> Value {
        json!({ "type": self.kind, "content": Value::Object(self.content.clone()) })
    }

    /// 校验通过后返回 payload。
    pub fn try_to_payload(&self) -> Result<Value, String> {
        self.validate()?;
        Ok(self.to_payload())
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn card_validation_and_payload() {
        let ok = MessageCard::tuwen("标题", "描述", "https://example.com/a", "https://example.com/p.png");
        assert!(ok.validate().is_ok());
        let payload = ok.to_payload();
        assert_eq!(payload["type"], "tuwen");
        assert_eq!(payload["content"]["title"], "标题");
        assert!(MessageCard::tuwen("", "d", "https://a", "https://b").validate().unwrap_err().contains("title 不能为空"));
        assert!(MessageCard::tuwen("t", "d", "http://a", "https://b").validate().unwrap_err().contains("https"));
        assert!(MessageCard::tuwen("t", "d", "https://a", "https://b").validate().is_ok());
        let long = "x".repeat(51);
        assert!(MessageCard::tuwen(&long, "d", "https://a", "https://b").validate().unwrap_err().contains("超过 50"));
        let mut bad = ok.clone();
        bad.kind = "other".into();
        assert!(bad.validate().unwrap_err().contains("暂不支持"));
    }

    #[test]
    fn media_content_types() {
        assert!(MediaImageContentTypes::is_supported("IMAGE/JPG; charset=utf-8"));
        assert!(MediaImageContentTypes::matches_file_name("a.PNG", "image/png"));
        assert!(!MediaImageContentTypes::matches_file_name("a.gif", "image/png"));
        assert_eq!(MediaImageContentTypes::from_file_name("noext"), None);
        let r = MediaImageRef { url: "qqbot-media://image/v1/t".into(), ..Default::default() };
        assert_eq!(r.to_markdown(Some("图"), 800, 400), "![图 #800px #400px](qqbot-media://image/v1/t)");
    }
}
