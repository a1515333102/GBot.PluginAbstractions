//! 示例插件：收到群 @ 消息 / 单聊消息时回显文本（对应 C# `GBot.Plugins.Echo`）。
//! 通过 C ABI + JSON 与宿主交互，验证插件契约链路。

use std::ffi::{c_char, c_void, CStr, CString};
use std::sync::{Mutex, OnceLock};

use gbot_plugin_api::abi::{free_c_string, into_c_string, HostFns, PluginEntry};
use gbot_plugin_api::{EventContext, PluginEventType, PluginInfo, ABI_VERSION};

struct EchoPlugin {
    host: HostFns,
    /// 设置示例：prefix 为回显前缀（默认 "echo: "）。
    settings: Mutex<serde_json::Value>,
}

impl EchoPlugin {
    fn call_host(&self, method: &str, payload: serde_json::Value) -> serde_json::Value {
        let Some(call) = self.host.call_json else {
            return serde_json::json!({"status":"failed","retcode":1500,"message":"宿主未提供 call_json"});
        };
        let Ok(c_method) = CString::new(method) else {
            return serde_json::json!({"status":"failed","retcode":1500,"message":"方法名含 NUL"});
        };
        let Ok(c_payload) = CString::new(payload.to_string()) else {
            return serde_json::json!({"status":"failed","retcode":1500,"message":"payload 含 NUL"});
        };
        let ptr = call(self.host.userdata, c_method.as_ptr(), c_payload.as_ptr());
        if ptr.is_null() {
            return serde_json::json!({"status":"failed","retcode":1500,"message":"宿主返回空"});
        }
        let text = unsafe { CStr::from_ptr(ptr) }.to_string_lossy().to_string();
        if let Some(free) = self.host.free_string {
            free(ptr);
        }
        serde_json::from_str(&text).unwrap_or_else(|_| serde_json::json!({"status":"failed","retcode":1500,"message":text}))
    }

    fn on_event(&mut self, ctx: &EventContext) -> i32 {
        let text = ctx.text.trim();
        if text.is_empty() || text.starts_with('/') {
            return 0;
        }
        if matches!(ctx.event_type, PluginEventType::GroupAtMessage | PluginEventType::C2cMessage) {
            let prefix = self
                .settings
                .lock()
                .ok()
                .and_then(|v| v.get("prefix").and_then(|p| p.as_str()).map(str::to_string))
                .unwrap_or_else(|| "echo: ".into());
            let _ = self.call_host("reply", serde_json::json!({"context": ctx, "message": format!("{prefix}{text}")}));
        }
        0
    }
}

static ENTRY: OnceLock<PluginEntry> = OnceLock::new();
static INFO_LOCK: Mutex<()> = Mutex::new(());

fn entry() -> PluginEntry {
    PluginEntry {
        abi_version: ABI_VERSION,
        create,
        destroy,
        info_json,
        on_load,
        on_enable,
        on_disable,
        on_unload,
        on_event,
        on_settings,
        on_settings_apply,
        free_string,
    }
}

extern "C" fn create(host: *const HostFns) -> *mut c_void {
    if host.is_null() {
        return std::ptr::null_mut();
    }
    let host = unsafe { *host };
    Box::into_raw(Box::new(EchoPlugin {
        host,
        settings: Mutex::new(serde_json::json!({"prefix": "echo: "})),
    })) as *mut c_void
}

extern "C" fn destroy(plugin: *mut c_void) {
    if !plugin.is_null() {
        unsafe { drop(Box::from_raw(plugin as *mut EchoPlugin)) };
    }
}

extern "C" fn info_json(_plugin: *mut c_void) -> *mut c_char {
    let _guard = INFO_LOCK.lock();
    let info = PluginInfo {
        id: "gbot-plugin-echo".into(),
        name: "Echo".into(),
        version: env!("CARGO_PKG_VERSION").into(),
        author: "BotDock".into(),
        description: "回显群 @ 与单聊消息".into(),
        homepage: String::new(),
    };
    into_c_string(serde_json::to_string(&info).unwrap_or_else(|_| "{}".into()))
}

extern "C" fn on_load(_plugin: *mut c_void) -> i32 {
    1
}
extern "C" fn on_enable(_plugin: *mut c_void) -> i32 {
    1
}
extern "C" fn on_disable(_plugin: *mut c_void) -> i32 {
    1
}
extern "C" fn on_unload(_plugin: *mut c_void) -> i32 {
    1
}

extern "C" fn on_event(plugin: *mut c_void, event_json: *const c_char) -> *mut c_char {
    if plugin.is_null() || event_json.is_null() {
        return into_c_string("0".into());
    }
    let text = unsafe { CStr::from_ptr(event_json) }.to_string_lossy();
    let code = match serde_json::from_str::<EventContext>(&text) {
        Ok(ctx) => {
            let plugin = unsafe { &mut *(plugin as *mut EchoPlugin) };
            plugin.on_event(&ctx)
        }
        Err(_) => 0,
    };
    into_c_string(code.to_string())
}

/// 设置 schema（对应 ABI `on_settings`）：text 类型前缀设置。
extern "C" fn on_settings(plugin: *mut c_void) -> *mut c_char {
    if plugin.is_null() {
        return into_c_string(String::new());
    }
    let plugin = unsafe { &*(plugin as *const EchoPlugin) };
    let prefix = plugin
        .settings
        .lock()
        .ok()
        .and_then(|v| v.get("prefix").cloned())
        .unwrap_or_else(|| serde_json::json!("echo: "));
    let schema = serde_json::json!({
        "title": "Echo 设置",
        "items": [
            {"key": "prefix", "label": "回显前缀", "type": "text", "value": prefix}
        ]
    });
    into_c_string(schema.to_string())
}

/// 应用设置（对应 ABI `on_settings_apply`）。
extern "C" fn on_settings_apply(plugin: *mut c_void, values_json: *const c_char) -> *mut c_char {
    if plugin.is_null() || values_json.is_null() {
        return into_c_string(serde_json::json!({"ok": false, "error": "参数为空"}).to_string());
    }
    let text = unsafe { CStr::from_ptr(values_json) }.to_string_lossy();
    let Ok(values) = serde_json::from_str::<serde_json::Value>(&text) else {
        return into_c_string(serde_json::json!({"ok": false, "error": "设置 JSON 无效"}).to_string());
    };
    let plugin = unsafe { &*(plugin as *const EchoPlugin) };
    if let Ok(mut guard) = plugin.settings.lock() {
        if let Some(obj) = values.as_object() {
            if let Some(p) = obj.get("prefix") {
                guard["prefix"] = p.clone();
            }
        }
    }
    into_c_string(serde_json::json!({"ok": true, "message": "已保存"}).to_string())
}

extern "C" fn free_string(ptr: *mut c_char) {
    unsafe { free_c_string(ptr) };
}

/// 宿主加载入口。`#[no_mangle]` 保证符号名固定为 `gbot_plugin_entry`。
#[no_mangle]
pub extern "C" fn gbot_plugin_entry(_host: *const HostFns) -> *const PluginEntry {
    ENTRY.get_or_init(entry) as *const PluginEntry
}
