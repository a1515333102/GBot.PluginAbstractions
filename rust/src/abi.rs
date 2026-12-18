//! 跨 DLL 的稳定 C ABI（宿主 ↔ 原生插件）。
//!
//! 约定：
//! - 跨边界只传 UTF-8 JSON 字符串（`*const c_char` / `*mut c_char`），由**分配方提供释放函数**：
//!   宿主分配的回调结果由插件调用 `HostFns::free_string` 释放；插件返回的字符串由宿主调用
//!   `PluginEntry::free_string` 释放。
//! - 事件回调返回 `"0"`（继续）或 `"1"`（阻止后续插件）的 JSON 字符串；保留字符串形式便于
//!   后续扩展返回体（如 `{"code":1,"mutate":{...}}`）。
//! - 原生插件不支持热卸载（Windows 上 `FreeLibrary` 无法保证无代码在栈上），
//!   宿主侧 `on_unload` 仅做逻辑卸载，库句柄保留到进程退出。

use std::ffi::{c_char, c_void};

/// 宿主提供的回调表。插件在 `create` 时收到该指针，生命周期覆盖插件全程。
#[repr(C)]
#[derive(Clone, Copy)]
pub struct HostFns {
    pub api_version: u32,
    pub userdata: *mut c_void,
    /// 调用宿主 API：`method` 为方法名（如 `reply` / `sendGroupMessage` / `callApi`），
    /// `payload_json` 为参数 JSON，返回结果 JSON（`ApiResponse` 结构）。
    pub call_json: Option<extern "C" fn(userdata: *mut c_void, method: *const c_char, payload_json: *const c_char) -> *mut c_char>,
    /// 释放宿主分配的字符串。
    pub free_string: Option<extern "C" fn(ptr: *mut c_char)>,
}

/// 插件导出的入口表。
#[repr(C)]
#[derive(Clone, Copy)]
pub struct PluginEntry {
    pub abi_version: u32,
    pub create: extern "C" fn(host: *const HostFns) -> *mut c_void,
    pub destroy: extern "C" fn(plugin: *mut c_void),
    /// 返回 `PluginInfo` JSON。
    pub info_json: extern "C" fn(plugin: *mut c_void) -> *mut c_char,
    pub on_load: extern "C" fn(plugin: *mut c_void) -> i32,
    pub on_enable: extern "C" fn(plugin: *mut c_void) -> i32,
    pub on_disable: extern "C" fn(plugin: *mut c_void) -> i32,
    pub on_unload: extern "C" fn(plugin: *mut c_void) -> i32,
    /// 入参 `EventContext` JSON，返回 `"0"` / `"1"`（或 `{"code":n}`）。
    pub on_event: extern "C" fn(plugin: *mut c_void, event_json: *const c_char) -> *mut c_char,
    /// 1.12 布局末尾字段：保持位置不变，后续新增字段一律追加在它之后。
    pub free_string: extern "C" fn(ptr: *mut c_char),
    /// 1.13 新增：返回设置面板 JSON schema（`{"title":"...","items":[{"key","label","type","value","options"?}]}`）；
    /// 无设置时返回空串或 `null`。字符串由宿主用 `free_string` 释放。
    pub on_settings: extern "C" fn(plugin: *mut c_void) -> *mut c_char,
    /// 1.13 新增：应用设置，入参 `{"key": value, ...}` JSON，返回 `{"ok":true,"message":"..."}`
    /// 或 `{"ok":false,"error":"..."}`。字符串由宿主用 `free_string` 释放。
    pub on_settings_apply: extern "C" fn(plugin: *mut c_void, values_json: *const c_char) -> *mut c_char,
}

/// 插件必须导出的入口符号名。
pub const ENTRY_SYMBOL: &[u8] = b"gbot_plugin_entry\0";

/// 插件实现辅助：把 Rust 字符串转成需要由 `free_string` 释放的堆指针。
pub fn into_c_string(s: String) -> *mut c_char {
    match std::ffi::CString::new(s) {
        Ok(c) => c.into_raw(),
        Err(_) => std::ffi::CString::new("").unwrap().into_raw(),
    }
}

/// 插件实现辅助：释放 `into_c_string` 产出的指针。
///
/// # Safety
/// 指针必须来自本模块的 `into_c_string` 且未被释放。
pub unsafe fn free_c_string(ptr: *mut c_char) {
    if !ptr.is_null() {
        unsafe { drop(std::ffi::CString::from_raw(ptr)) };
    }
}
