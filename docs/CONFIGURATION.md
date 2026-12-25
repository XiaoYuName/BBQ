# 配置与资源

## Addressables

运行时配置和预制体位于 `Assets/AddressableAssets/Remote`。目录名 Remote 是资源组织约定，模板默认 Local Profile，远程目录构建关闭，实际打包进本地内容，不需要 CDN。

当前基础资源包括 AudioConfiguration、XMixer、MusicSource、Luban 示例 JSON 和 UI 表 JSON。地址使用完整 Assets 路径。一键生成会自动登记 Luban JSON；新加 UI 预制体等资源仍需登记到 Addressables，只有生成 AssetKeys 不等于登记成功。

自动分组配置位于 `Assets/Editor/AddressableTools/BuildConfiguration.asset`。修改分组前确认目标目录与 ClearTargetGroupBeforeBuild，避免清除其他业务组。配置远程发布时再单独建立远程 Profile，并填写真实 URL。

## 生成链

| 产物 | 来源与入口 |
| --- | --- |
| `Game/Generated/Luban` | `ExcelTool/LubanTools/DataTables/gen_client.bat` |
| `Game/Generated/Keys/AssetKeys.cs` | AddressableKeyGeneratorOdinWindow，扫描 Remote |
| `Game/Generated/LubanManager.Generated.cs` | LubanManagerGeneratorWindow |
| `Game/Generated/Keys/UIKeys.cs` | UIPageData.xlsx → Luban 导出的 tbuipagedata.json |
| `Game/Generated/Keys/AudioKeys.cs` | AudioConfiguration |
| `Game/Generated/XLua` | Tools/UnityFramework/Lua/Generate CSharp Bindings |
| `AddressableAssets/Local/Lua` | Scripts/Lua → Export Lua Sources，完整路径地址，标签 lua |

从菜单 `Luban/配置生成工具` 或 F6 打开 ConfigTools，点击“一键生成配置”。顺序为 Luban（含 UI 表与 JSON 地址登记）→ AssetKeys → LubanManager → UIKeys → AudioKeys，分步按钮复用相同实现。生成期间延后程序集重载，避免流程中途被新生成代码打断。已移除独立的 `XFramework/UI/生成 UIKeys` 菜单。

UI 的唯一配置源为 `ExcelTool/LubanTools/DataTables/Datas/UIPageData.xlsx`，前三行为 Luban 表头，从第 4 行填写 PageID、PagePath、UIParent、isTween、isMouseRightHide、Description。UIParent 可选 UIPanel、UIDialogue、UIPop、UITop；PageID 必须唯一，PagePath 填完整预制体 Addressables 地址。空表是合法模板状态，导出 `[]` 和空 UIKeys；不需要额外创建 ScriptableObject 配置。

`Defines/ui.xml` 定义 UIPageData、TbUIPageData 和 UIParentLayer，数据类与枚举统一生成到 `Game/Generated/Luban`。UISystem 异步预载 `tbuipagedata.json`，通过 LubanManager 使用同一份缓存。不要直接修改生成的 C# 或 JSON。AudioKeys 继续读取 AudioConfiguration，空音频列表同样合法。

Luban schema 位于 `DataTables/Defines`，默认包含通用示例 `Datas/example.json` 和空的 UIPageData.xlsx。示例 JSON 输入格式是单条对象，导出的 `tbexampleconfig.json` 为表数组。新工程可增加自己的 Excel/JSON schema 与数据。BAT 使用脚本所在目录定位，支持含空格的工程路径，失败时返回非零退出码，不弹 pause 阻塞自动化。直接运行 BAT 只生成数据和类型，完整的 Key、Manager 和资源登记使用 ConfigTools 一键流程。

## 音频

AudioConfiguration 默认空播放列表，保留混音器分组、快照和 MusicSource 池化预制体。添加音频时配置唯一 ID 与有效 AudioClip，随后生成 AudioKeys。模板不再保留空音源引用的旧玩法条目。

## 本地化与字体

语言设置位于 `Assets/Settings/Localization Settings.asset`；保留简体中文、日语两个 Locale。当前无游戏文本表，按新项目需要创建表集合。GlobalVariables 默认空，业务自己定义全局变量。

LanguageManager 等待 Localization 初始化后选择语言，保存的索引超出当前语言列表时会限制到有效范围。通用控件使用 LocalSelectedData，不引用游戏生成的 Luban bean。

TMP 默认字体与欢迎页使用现有 DingTalk-JinBuTi SDF。更换字体时同时更新 TMP Settings、页面引用与字体材料。字体和其他外部资源的许可文件应随资源维护。

## 依赖

UPM 包版本以 manifest/lock 为唯一来源。核心为 URP、Addressables、Input System、Localization、UniTask、Luban；保留原有 Odin、DOTween、PoolManager、Spine、Live2D、Text Animator 等插件及供应商文件。MCP 与 Pipeline 保留。XLua 为随仓库维护的源码和原生插件，来源与使用方式见 [Lua 开发](LUA.md)。

本轮未进行第三方包大版本升级或完整瘦身。移除插件前先检查运行时和编辑器引用，例如 UIBase 使用 DOTween，GameBase 与配置 Inspector 使用 Odin，AudioManager 使用 PoolManager。原内网 registry 和已删除包的项目配置不再使用。
