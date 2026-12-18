# BotDock Rust 插件契约（`gbot-plugin-api`）

对应 C# 版 `GBot.PluginAbstractions`，但跨 DLL 边界走 **C ABI + UTF-8 JSON**，不跨边界传 Rust 类型；
因此插件可用任意 Rust 版本编译（只要 `abi_version` 主版本一致）。

- 契约版本：`ABI_MAJOR = 1`、`ABI_MINOR = 13`、`ABI_PATCH = 0`（`ABI_VERSION = 11300`）
- 兼容性：`PluginEntry` 结构布局随 minor 变化（1.13 在 `free_string` 之后追加 `on_settings` / `on_settings_apply`），宿主校验 **主版本+次版本一致**（`abi_version / 100 == 11300 / 100`）；旧 1.12 插件需用本契约重新编译。
- 入口符号：`gbot_plugin_entry`（导出 `*const PluginEntry`）
- 插件回调（按结构体字段顺序）：`create/destroy/info_json/on_load/on_enable/on_disable/on_unload/on_event/free_string/on_settings/on_settings_apply`
- 宿主回调：`HostFns::call_json(userdata, method, payload_json)`，方法名与 `HostApi` trait 对应（camelCase，见宿主 `plugin_host.rs`）
- 模型：`models.rs`（事件/消息/ApiResponse）、`group_models.rs`（群/成员/审批/禁言/公告 29 类型）、
  `menu_panel_models.rs`（自定义菜单/指令面板）、`media_models.rs`（MediaFileType/素材图/MessageCard）、
  `user_models.rs`（BotUserInfo/OnlineRobotInfo/GatewayTrafficInfo/错误码）

## 设置回调（1.13 新增）

- `on_settings(plugin) -> *mut c_char`：返回设置面板 JSON schema，无设置返回空串或 `null`：
  ```json
  {"title":"Echo 设置","items":[{"key":"prefix","label":"回显前缀","type":"text","value":"echo: "}]}
  ```
  `type` 支持 `text` / `number` / `bool` / `select`（`select` 附 `options: string[]`）。
- `on_settings_apply(plugin, values_json) -> *mut c_char`：入参 `{"key": value, ...}`，
  返回 `{"ok":true,"message":"已保存"}` 或 `{"ok":false,"error":"..."}`。

返回的字符串均由宿主调用 `free_string` 释放。

## 示例插件

`examples/gbot-plugin-echo`：回显群 @ 与单聊消息，并通过 `on_settings` 暴露「回显前缀」设置。

```bash
cargo build --manifest-path rust/examples/gbot-plugin-echo/Cargo.toml --release
# 将 target/release/gbot_plugin_echo.dll 复制到 BotDock 的 plugin/ 目录
```

> 注意：C# 插件 DLL 与 Rust 宿主 **不兼容**。Rust 版插件市场读取市场仓 `rust` 分支，只收录用本契约编译的原生插件。
