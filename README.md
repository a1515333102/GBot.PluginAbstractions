# GBot.PluginAbstractions

GBot 插件契约（公开）。主程序 GBot / BotDock 可为私有；插件作者引用本仓库即可开发与打包。

当前 ABI：`PluginAbstractionsVersion` = **1.12.0**（`Major = 1`，市场清单 `abstractionsMajor` 填 `1`）
目标框架：`net10.0`（与宿主一致；1.6.0 及以前为 `net8.0`，宿主已升级 .NET 10）

## 引用方式

```xml
<ItemGroup>
  <ProjectReference Include="..\GBot.PluginAbstractions\src\GBot.PluginAbstractions\GBot.PluginAbstractions.csproj">
    <Private>false</Private>
  </ProjectReference>
</ItemGroup>
```

或把本仓 clone 到本地后 `dotnet add reference`。

**重要：** 打包进市场的 zip **不要**包含 `GBot.PluginAbstractions.dll`（`Private=false`）。

## 版本变化

| 版本 | 主要变化 |
|------|----------|
| 1.12.0 | 群公告：`GetGroupAnnouncementsAsync`（`GET /v2/groups/{group_openid}/announces`）+ `GroupAnnouncement` / `GroupAnnouncementList`（公告与入群须知合并，游标分页，`FromResponse`）；群状态事件：`PluginEventType` 40~43（`GroupBotProactiveMsgChange` / `GroupBotRecvScopeChange` / `GroupBotPermissionChange` / `GroupMemberRoleChange`）与 `BotPluginBase` 对应回调，`EventContext` 增 `OperatorOpenId` / `BotOpenId` / `AllowProactiveMsg` / `PreviousAllowProactiveMsg` / `RecvMsgSetting` / `PreviousRecvMsgSetting` / `PreviousMemberRole` / `AdminPermissions` / `PermissionChanges`；`GroupInfo` 增 `UnionGroupOpenId` / `OwnerOpenId` / `OwnerUnionOpenId`，`GroupBotState` 增 `AdminPermissions`，群模型补齐 `JsonPropertyName` |
| 1.11.0 | 用户资料：`GetUserInfoAsync`（`GET /v2/users/{user_openid}/info`，10 QPS）+ `BotUserInfo`（`username` / `avatar` / `union_openid` / `allow_proactive_msg`，`FromResponse` 解析）；撤回错误码：`OfficialErrorCodes`（40064004 超时 / 40064009 他人已撤回 / 40064010 自己已撤回 / 40062003 无权限 / 50065001 可重试 / 40184001 无好友关系）与 `ApiResponse.IsRecalledByOther` / `IsRecalledBySelf` / `IsAlreadyRecalled` |
| 1.10.0 | `MentionInfo.Scope` / `IsAtAll`（`<@all>` 还原为「@全体成员」并生成 scope=all 的 at 段，`EventContext.MentionsAll`）；`GROUP_JOIN_REQUEST` 问答 `ReviewQaList`（`JoinReviewQa`），问答并入 `Text`；交互回调全量字段 `InteractionType` / `ButtonData` / `ButtonId` / `InteractionMessageId` / `FeatureId` / `FeedbackOption` / `FeedbackChecked` / `InteractionAction` / `AuthorizeOptScene` / `AuthorizeScope` / `ApplicationId` / `EventScene`，`Scene` 按官方 `scene`/`chat_type` 判定；`FRIEND_ADD` 来源 `FriendScene` / `SceneParam` / `ShortCode`；`GroupMemberRemove` 的 `MemberUserOpenId` |
| 1.9.0 | 群消息字段补齐：`EventContext.MemberNickname`（群名片 `author.member_nickname`）、`EventContext.UnionGroupOpenId`（`d.union_group_openid`）、`EventContext.DisplayNickname`（群名片 → QQ 昵称 → 空串）；`SenderDisplay` 改为群名片优先；`MentionInfo.MemberNickname`；`MessageSegment.At` 新增 6 参重载（原 5 参保留） |
| 1.8.0 | 素材管理：`PrepareMediaImageAsync` / `CompleteMediaImageAsync` / `UploadMediaImageAsync` / `UploadMediaImageFromUrlAsync` / `ListMediaImagesAsync` / `DeleteMediaImageAsync`，Markdown 用 `qqbot-media://` 预上传图（`MediaImageRef.ToMarkdown`）；`EventContext.UnionUserAccount`；TFM 对齐 `net10.0` |
| 1.7.0 | 图文卡片：`MessageCard.Tuwen(...)` + `SendGroupCardAsync` / `SendPrivateCardAsync` / `ReplyCardAsync`（`msg_type=8`），`OfficialMsgTypes.Card` |
| 1.6.0 | 群成员列表/详情、批量移除、成员黑名单、入群自动审批策略；`ListRobots` / `GetGatewayTraffic` |
| 1.5.0 | 自定义菜单 / 指令面板、群成员角色缓存、网关流量信息 |

> 契约升级**只新增方法/类型**时对既有插件二进制兼容（插件照常加载）；要调用新接口，插件需按新版本重新编译。

## 上架

见 https://github.com/a1515333102/GBot-PluginMarketplace/blob/master/CONTRIBUTING.md

## Rust 契约（`rust` 分支）

Rust 版 BotDock 使用 C ABI + JSON 契约，位于本分支 `rust/` 目录（crate `gbot-plugin-api` 1.13.0，ABI `1.13.0`，在 C# 1.12.0 基础上新增 `on_settings` / `on_settings_apply` 设置回调）。

- 文档：`rust/README.md`
- 示例插件：`rust/examples/gbot-plugin-echo`
- **C# 插件 DLL 与 Rust 宿主不兼容**；Rust 插件市场使用市场仓 `rust` 分支，只收录用该契约编译的原生插件。
