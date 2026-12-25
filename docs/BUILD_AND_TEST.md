# 构建与验证

## 检查范围

日常开发做真实编译、Console 检查，以及必要的局部运行确认；不主动全量回归，也不因代码修改自动构建。只有用户明确要求打包构建时，执行一次与该构建对应的回归。纯文档修改只核对内容、链接和 Git 差异。

## 生成与编译

在仓库根执行：

```powershell
& .\ExcelTool\LubanTools\DataTables\gen_client.bat
```

通常直接使用 Unity 菜单 `Luban/配置生成工具`（F6）的“一键生成配置”，它会调用上述 BAT，登记 Luban JSON，并继续生成 AssetKeys、LubanManager、UIKeys 和 AudioKeys。完成后等待编译并检查 Console。不要用生成的 csproj 编译结果代替 Unity 的实际导入与编译。

Lua 改动按 [Lua 生成流程](LUA.md) 导出；C# 桥接或委托签名改变后，先运行 Generate CSharp Bindings 并等待编译。PlayerBuilder 会在 Addressables 内容构建前导出 Lua；直接调用其他构建入口前需手动导出，预处理器会阻止遗漏或过期导出。此过程不会自动发起构建或全量回归。

## 回归检查

| 检查 | 入口 | 结果 |
| --- | --- | --- |
| 编辑器检查 | 菜单 `Tools/UnityFramework/Run Edit Checks` | `Logs/TemplateValidation-EditMode.json` |
| 运行时检查 | Play 后调用 `TemplateValidation.StartPlayChecks()` | `Logs/TemplateValidation-PlayMode.json` |

检查代码位于 `Assets/Editor/Template/TemplateValidation.cs`，属于项目自带检查器，不冒充 Unity Test Runner 的 NUnit 测试。异常表示失败，只有全部通过才写成功报告。存档用项目 Temp 下独立目录，不读写玩家档案。

编辑器检查覆盖存档往返、原子替换、另存、坏档、版本、权重边界，以及模板资源配置。运行时检查覆盖启动、重复初始化、输入订阅、资源引用、对象池和示例 UI。

明确打包时根据目标选择加载模式和检查范围，避免反复运行整套检查。LocalAssetDatabase 通过不能代替 Player 的 Addressables 结果，默认 Domain Reload 通过也不能推断关闭该选项的行为。

## Windows 构建

`Assets/Editor/BuildTools/PlayerBuildConfig.asset` 是一键出包配置，PlayerBuildWindow 为操作界面。流程包含设置校验、应用 PlayerSettings、资源登记、Addressables 内容构建、Windows64 Player 构建及版本文件生成。

正式出包前同步产品标识、版本和输出路径。IL2CPP 需要对应 Unity 模块与本机 C++ 工具链。构建产物放 `Build`，不提交版本库。Mono 与 IL2CPP 的结果分开记录。

Pipeline 也可以对已打开工程发起构建：

```powershell
unity command --project-path (Get-Location).Path build run --target StandaloneWindows64 --output-path Build/TemplateSmoke/UnityFramework.exe --confirm true
unity command --project-path (Get-Location).Path build status
```

前一个命令只表示排队成功，必须等待 status 的最终结果。构建前确认 Addressables 内容已构建且构建场景为 Root。验收结果见 [状态页](STATUS.md)。
