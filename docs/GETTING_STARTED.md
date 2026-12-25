# 新工程接入

## 环境

- Unity **6000.4.8f1**，Windows 构建需安装 Windows Build Support。
- Git；首次打开需要恢复 Unity 与 Git 包依赖。
- 运行 Luban 导出需要 .NET 8 Runtime；不导表时不影响已生成代码运行。
- Unity CLI 是 Pipeline 命令行客户端；只通过 Unity 编辑器或 MCP 操作时可以不使用 CLI。

## 创建工程

以受 Git 管理的文件创建新仓库。保留 `Assets`、`Packages`、`ProjectSettings`、`ExcelTool`、`docs`、README、AGENTS 和 Git 配置。新仓库不继承本机缓存、旧构建或存档。

打开后先确认 Unity Console 没有编译错误，再打开 `Assets/Scenes/Root/Root.unity`。该场景同时是唯一启用的构建场景。Play 后欢迎页按钮可点击，Console 出现 `[UnityFramework] Ready`。

默认使用 URP 3D Forward、Linear 色彩空间和透视主相机。Root 的 `TemplateWorld` 包含地面、立方体、球体、方向光与全局 Volume，便于接入模型和检查材质。渲染参数与插件接入位置见 [配置与资源](CONFIGURATION.md#3d-渲染与场景)。

## 修改工程身份

| 位置 | 修改项 |
| --- | --- |
| Project Settings → Player | Company Name、Product Name、平台 Application Identifier、版本 |
| `Assets/Editor/BuildTools/PlayerBuildConfig.asset` | 同步公司、产品、包名、版本、输出目录 |
| README 与状态页 | 新项目名称、玩法入口、实际验证范围 |

构建工具会将 PlayerBuildConfig 写回 PlayerSettings，两处需要保持一致。存档路径由 `Application.persistentDataPath` 决定，更换工程身份后会使用独立位置。

## 接入业务

`GameManager.Ready` 表示框架服务已就绪。业务脚本位于 `Assets/Scripts/Game`，可订阅 Ready，或者等待 `GameManager.Instance.Initialized()`。订阅时应检查 `IsReady`，防止错过已经发生的事件；销毁时取消订阅。

欢迎页由 Root 场景中的 `TemplateWelcome` 节点和 `Game/UI/TemplateWelcomeUI.cs` 组成。接入正式首页后可一起删除，Framework 不依赖该示例。保留 GameManager 及其管理器子节点，避免破坏装配。

`TemplateWorld` 属于当前场景，可按业务替换。`GameManager/CameraList` 中的主相机和 UI 相机随框架常驻，接入相机插件时可由插件驱动主相机。切换到独立业务场景时，在目标场景配置自己的光源、Volume 和环境。

Lua 已在 Root 中装配：入口是 `Assets/Scripts/Lua/Main.lua`，业务示例在 `Scripts/Lua/Game`。默认编辑器直接读取源文件，欢迎页按钮会向 Lua 发消息；生成和资源加载模式见 [XLua 与 Lua 开发](LUA.md)。

不要把新玩法重新塞入 Framework，也不要在复制模板后立即批量改 GUID 或程序集名。现有 `.meta` 是场景、预制体和配置之间的引用依据。
