//! 自定义菜单与指令面板模型（对应 C# `MenuPanelModels.cs`）。

use serde::{Deserialize, Serialize};

// ── 自定义菜单（C2C）：GET/PUT /v2/menu ──

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotGlobalMenuResult {
    pub version: i32,
    pub menu: Option<BotMenu>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotMenu {
    pub items: Vec<BotMenuItem>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotMenuItem {
    pub name: String,
    #[serde(rename = "type")]
    pub kind: String,
    pub sub_menu_items: Option<Vec<BotSubMenuItem>>,
    pub send_message: Option<String>,
    pub link: Option<String>,
    pub switch: Option<BotMenuSwitch>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotSubMenuItem {
    pub name: String,
    #[serde(rename = "type")]
    pub kind: String,
    pub send_message: Option<String>,
    pub link: Option<String>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotMenuSwitch {
    pub switch_id: String,
    #[serde(rename = "default")]
    pub default_value: bool,
}

// ── 指令面板：/v2/panels ──

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotCommandPanelList {
    pub records: Vec<BotCommandPanelRecord>,
    pub next_cursor: String,
    pub is_end: bool,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotCommandPanelRecord {
    pub panel_id: String,
    pub scope: String,
    pub target_type: String,
    pub panel: Option<BotCommandPanel>,
    pub created_at: String,
    pub updated_at: String,
    pub version: i32,
    pub user_openids: Option<Vec<String>>,
    pub group_openids: Option<Vec<String>>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotCommandPanel {
    pub items: Vec<BotCommandPanelItem>,
    pub remark: Option<String>,
    pub version: Option<i32>,
}

#[derive(Debug, Clone, Default, Serialize, Deserialize)]
#[serde(default)]
pub struct BotCommandPanelItem {
    pub name: String,
    pub desc: Option<String>,
    #[serde(rename = "type")]
    pub kind: String,
    pub only_admin: bool,
    pub link: Option<String>,
}
