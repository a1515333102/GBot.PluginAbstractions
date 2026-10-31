namespace GBot.PluginAbstractions;

/// <summary>宿主已配置/会话中的机器人，供插件设置勾选。</summary>
public readonly record struct OnlineRobotInfo(
    string AppId,
    string DisplayName,
    string? AvatarUrl,
    bool IsConnected);
