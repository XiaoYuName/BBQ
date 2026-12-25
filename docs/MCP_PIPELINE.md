# Unity MCP 与 Pipeline

项目保留 `com.coplaydev.unity-mcp` 和 `com.unity.pipeline`。旧工程自制 Prefab/Compile/SourceCode MCP 的启动脚本已经不存在，对应 `.mcp.json`、`.ai` 与 `.codex` 配置已移除。工具入口以当前安装包为准。

## MCP for Unity

在 Window → MCP for Unity 的 Connect 页启动本地服务并连接会话。当前使用 HTTP Local；实际 URL 以窗口显示为准。本机曾使用 8848，不应把端口当成所有开发机器的固定值。

先读取 `mcpforunity://instances`，用当前项目的 `Name@hash` 调用 set_active_instance，再读 custom-tools 和 editor/state。多个工程同时打开时必须明确实例，不能默认选第一个。

修改脚本后 refresh_unity 请求编译，等待 editor/state 就绪，再读取 read_console。编译失败时先修代码；运行模式切换和 Domain Reload 期间短暂断连应等待后重试。

## Unity Pipeline

Project Settings → Pipeline → Editor 控制服务。Port 为 0 表示自动分配；Actual Port 以当前编辑器为准。安装后的包文档位于 PackageCache 对应版本的 `Documentation~`。

本项目实际安装的 0.10.0-exp.1 将编辑器配置保存在 `UserSettings/Packages/com.unity.pipeline/EditorPipelineConfig.json`，不入库。旧 `Assets/Settings/Pipeline/EditorPipelineManager.asset` 已失效并删除；不要照参考工程旧版本文档恢复它。

CLI 每次指定工程路径：

```powershell
$projectRoot = (Get-Location).Path
unity command --project-path $projectRoot editor status
# 以下回归命令仅在明确要求打包构建时使用，日常修改不运行整套检查。
unity command --project-path $projectRoot script eval --code 'return TemplateValidation.RunEditChecks();'
# 进入 Play 并等待 Ready 后执行；每次新 Play 会话执行一次按钮检查。
unity command --project-path $projectRoot script eval --code 'return await TemplateValidation.RunPlayChecks();'
unity command --project-path $projectRoot capture game_view --source screen --output-path Logs/TemplateWelcome.png --width 1280 --height 720
```

Pipeline 通过 `Library/Pipeline/.unity-pipeline-port` 发现端口和会话认证，CLI 自动处理。不复制该文件，不提交其中凭据。使用状态、代码求值或截图之前先确认返回的 projectPath 是当前工程。

MCP 与 Pipeline 是两条独立通道。连接失败时分别检查其面板、端口和会话状态，不恢复旧项目已经删除的 PowerShell Bridge。
