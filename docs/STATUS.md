# 当前状态

更新日期：2026-11-17。此页是模板剥离与验证结果的唯一记录，测试通过范围不等于所有通用插件功能均已验收。

## 本轮剥离

- 删除旧项目报告、教程、剧情说明和失效代理说明，重建 README、AGENTS 与 docs 专题索引。
- 删除娃娃机修复脚本、旧玩法标签/层、旧资源 Key、音频条目、存档业务字段和全局金币变量。
- 移除 Root 中失效 InventoryManager、旧 GameDataManager、旧首页和重复 PlayerInput；建立中性的欢迎页。
- 通用代码迁入 Framework，入口与生成文件留在 Game；迁移保留已有 `.meta` GUID。
- 清理过时的构建 Profile、第三方已卸载功能设置、旧 MCP Bridge 配置、IDE 工程缓存、截图和内容构建产物。
- 清除内网 registry；Git 包固定到实际安装提交；保留已安装 MCP/Pipeline 与供应商依赖。
- 修复初始化/释放、输入重复订阅、本地化索引、资源句柄复用、回调引用计数、UI 并发创建、对象池复用、存档写入及加权随机溢出。
- Luban 替换为通用示例，修正输出目录与自动化退出码；空 UI/音频表可生成空 Key 类。
- 按 Nikke 参考接入 XLua 源码和配套原生库，重新实现通用加载/生命周期桥接，未带入其游戏业务与生成绑定。
- 加入 Lua Main、Class、EventBus、UnityObject、UIBase、UI 装配与示例；提供源码导出、模板专用 C# 绑定和裁剪保留配置。
- 修复并发等待初始化：GameManager 与 LuaManager 使用 AsyncLazy，允许 Lua 组件和启动入口同时等待。

## 已执行的验证记录

以下回归在用户明确“仅打包时回归”的偏好之前已完成，保留原始结果。本轮后续只做编译、静态检查、文档核对和新增 Lua 的局部确认，没有重新运行整套回归或 Player 构建。

| 项目 | 结果 |
| --- | --- |
| Unity 编辑器 | 6000.4.8f1，脚本编译通过 |
| MCP 与 Pipeline | 均确认路由到当前 UnityFramework 工程 |
| Luban | schema 与示例 JSON 导出成功 |
| 编辑器回归 | 20 项通过，涵盖存档、权重、模板资源与场景 |
| 本地加载 Play 回归 | 15 项通过，涵盖初始化、输入、资源池与示例 UI |
| 欢迎页 | Pipeline 截图检查通过，按钮可响应 |

原始运行记录位于本机 Logs，生成产物不提交。没有执行 Windows Player、IL2CPP、独立 Addressables 内容构建、关闭 Domain Reload 或远程加载验收；这些结果不由编辑器检查推断。

## XLua 接入的局部确认

| 项目 | 实际结果 |
| --- | --- |
| Unity C# 编译 | 加入 XLua、生成绑定和并发初始化修复后编译通过；功能确认结束时 Console 无错误/警告 |
| 原生库 | 本机 Windows x64 编辑器创建 LuaEnv 成功；Lua 5.3，XLua native interface 105 |
| Lua 导出 | 8 个模块语法检查、`.lua.txt` 导出与 Addressables 登记完成 |
| 编辑器源码模式 | Main 初始化、C# → Lua 消息、Tick、释放正常 |
| Lua UI 桥接 | 临时 UI 对象按钮回调正常；Unbind 后回调移除；Runtime.Dispose 解除组件绑定 |
| Addressables 模式 | 编辑器非 Play 预载尝试超时，已清理临时对象；改在 Play 中确认实际资源路径，LuaManager 就绪、ExampleBehaviour 绑定及消息正常 |
| 启动并发 | 首次局部运行发现 Preserve 多等待者异常，改为 AsyncLazy 后同路径通过 |
| 退出 | 停止 Play 后 Console 无 Lua 回调残留或环境释放异常；场景恢复默认源码模式 |
| 静态检查 | 第一方场景/配置和 XLua 模板引用无失效 GUID，Assets 无重复 GUID；文档本地链接有效 |

这不是 Player 或移动平台验收。已随仓库保存其他平台原生文件，但未构建 Android、iOS、macOS、Linux；Windows IL2CPP/AOT 仍需明确打包时验证。接入和使用细节见 [LUA](LUA.md)。

XLua 接入收尾期间 MCP 曾出现 WebSocket 断连，Pipeline 主线程状态请求也超时；当时未重复功能验证或重启编辑器。后续 UI 配置接入时 MCP 已恢复并确认路由到当前工程，未重新检查 Pipeline。上表保留此前实际成功的编译与功能确认。场景文件已保存为源码模式，静态检查记录在本机 `Logs/TemplateFinalStaticChecks.json`。

## UI 配置统一接入

- 参考 AFramework，将 UI 配置源统一为 `Datas/UIPageData.xlsx`；删除旧 ScriptableObject 配置和独立 UIKeys 菜单。
- `Luban/配置生成工具`（F6）的一键流程包含 UI 表导出、JSON Addressables 登记、AssetKeys、LubanManager、UIKeys 与 AudioKeys；分步按钮保留。
- UISystem 使用 Luban 表缓存；LubanManager 纳入初始化与逆序释放，修正未加载表和解析失败的资源释放。
- 模板原 UI 配置为空，新表也保持为空，不引入参考工程的游戏页面。

| 项目 | 实际结果 |
| --- | --- |
| Excel | 表头、字段类型和枚举选项检查完成，渲染确认可读；Luban 成功读取并导出 |
| 一键生成 | 在当前 Unity 编辑器实际执行完整五步，全部成功；生成 UI 数据类、枚举、表、JSON、Key 与 Manager |
| 资源登记 | UI JSON 地址为完整 Assets 路径，已登记 Addressables；旧配置条目移除 |
| 编译与入口 | Unity 编译完成，Console 无错误/警告；新 F6 菜单有效，旧 UIKeys 菜单已移除 |
| 局部数据检查 | 空 UI 表正常解析；内存样例的 UIParent、布尔字段解析正确，缺失 PageID 返回空 |

本次没有运行 Play、全量回归或 Player 构建；局部数据检查不等同于新 UI 页面的运行验收。使用方法见 [配置与资源](CONFIGURATION.md)。

## 当前工程编译与层配置修复（2026-11-17）

- 通过 Pipeline 确认连接当前 `D:/GitLabProject/StrinovaDE` 编辑器，实际端口为 7802。
- `Coffee.UIExtensions` 的 CS0234 来自 Unmask 包解析失败，Console 同时记录了缓存目录重命名的 `EPERM`。执行 Package Resolve 后，`com.coffee.unmask` 1.4.2 恢复加载，运行中可解析 `Coffee.UIExtensions.Unmask` 类型。
- 修正 `ProjectSettings/TagManager.asset` 的 23 个空 Layer 项，将裸序列项改为显式空字符串。重新导入后，自定义 Layer 与 Sorting Layer 载入恢复。

| 项目 | 实际结果 |
| --- | --- |
| 依赖与程序集 | Unmask 已安装，类型来自 `Coffee.UnmaskForUGUI`；包解析后完成程序集重载 |
| 编译 | `script recompile_status` 为 `up_to_date`，`failed=false`、`compilationFailed=false`，错误列表为空 |
| 层配置 | 9 个具名 Layer 和 12 个 Sorting Layer 可读，原有 Sorting Layer ID 对应一致 |
| Console | 保存原始日志并清理后，重新导入和 Refresh 检查完成，当前错误 0、警告 0 |
| 编辑器状态 | `ready`，`compiling=false`，`domainReloadInProgress=false`，Play 停止 |

本次验证范围为包解析、编译、层配置读取与 Console 检查。原始日志位于本机 `Logs/CompileRepair-ConsoleBeforeRefresh.json`，最终状态位于 `Logs/CompileRepair-Final.json`。本轮未运行 Play、全量回归或 Player 构建。

## 通用 3D 模板配置（2026-11-17）

默认渲染入口改为项目自己的 `Assets/Settings/URP/Renderer3D.asset`，使用 Forward。配置了 Linear、HDR、4× MSAA、深度与不透明纹理、主光级联软阴影以及附加光阴影。Root 使用透视主相机和 UI Overlay 相机 Stack，场景局部的 `TemplateWorld` 提供方向光、渐变环境光、程序化天空盒、地面与基础几何体。参数与插件接入位置见 [配置与资源](CONFIGURATION.md#3d-渲染与场景)。

| 项目 | 实际结果 |
| --- | --- |
| Pipeline | 所有命令显式定位 `D:/GitLabProject/StrinovaDE`，Unity 6000.4.8f1 |
| 编译 | Refresh 后 `recompile_status=up_to_date`，`failed=false`，`compilationFailed=false` |
| Root 启动 | Play 后 `GameManager.IsReady=true`，`InitializationError=null` |
| 渲染 | 实际主相机为 Perspective，运行 Renderer 为 UniversalRenderer，Linear 与 4× MSAA 生效；截图确认天空、3D 几何体与阴影可见 |
| 环境光 | 首次检查发现 Skybox 环境探针系数为 0，改用 Gradient（Trilight）；保存并重新打开场景后，Play 的环境探针系数大于 0 |
| UI | 主相机 Stack 正确引用 UICamera；Input System 模拟点击欢迎页按钮后显示 `UI input works · Clicks: 1` |
| 场景引用与物理 | 缺失脚本数为 0；3D Physics 射线命中 Ground 层地面 |
| 存档隔离 | 临时编辑器验证钩子在 Start 前将存档服务指向 `Temp/Framework3DSmokeSaves`，运行时核对了实际路径；结束后移除钩子及其 `.meta` |
| Console | 局部运行与退出检查的错误 0、警告 0 |

本轮结果来自 Unity Editor 的编译与局部 Play 检查。欢迎页更新后，TMP 自动生成了 `G`、`3` 的字形与图集数据。运行记录位于本机 `Logs/Framework3D-PlayCheck.json`、`Logs/Framework3D-Console.json`，截图为 `Logs/Framework3D-Play.png`。

## Magica Cloth 2 导入（2026-11-17）

从用户提供的 `Magica Cloth 2 2.18.5 [242307].unitypackage` 导入插件、示例和供应商许可。安装位置为 `Assets/MagicaCloth2`，依赖版本见 [配置与资源](CONFIGURATION.md#magica-cloth-2)。

| 项目 | 实际结果 |
| --- | --- |
| 包内容 | 328 个资源和 407 个 `.meta` 路径齐全，GUID 与原包一致 |
| 源码 | 176 个 C# 文件与原包 SHA-256 一致；Unity 导入器重新序列化了 26 个示例材质 |
| 版本与程序集 | 版本常量为 2.18.5，组件 `MagicaCloth2.MagicaCloth` 可解析，运行时 `MagicaClothV2` 与编辑器 `MagicaClothV2.Editor` 已加载 |
| 依赖 | Burst 1.8.29、Collections 6.4.0、Mathematics 1.3.3 已注册为直接依赖 |
| 编译 | Refresh 后 `recompile_status=up_to_date`，`failed=false`、`compilationFailed=false`，编译错误列表为空 |
| 导入日志 | 重编译记录了 SRDebugger、DamageNumbersPro、Odin、Live2D 的 17 条 CS0618 警告；Domain Reload 期间 Pipeline 状态请求出现连接与响应释放错误，重载完成后恢复 |
| 最终状态 | 保存导入日志后清理 Console，刷新与类型检查后错误 0、警告 0；Root 场景已保存，Play 停止 |

本轮执行了资源与 GUID 核对、依赖解析、编译和类型加载检查。日志位于本机 `Logs/MagicaCloth2-PackageVerification.json`、`Logs/MagicaCloth2-ImportConsole.json` 和 `Logs/MagicaCloth2-EditorCheck.json`。

## 边界

- 模板提供通用服务和示例，不含具体游戏玩法，也不兼容旧游戏存档格式。
- 保留第三方依赖，未宣称完成独立 UPM 打包、全插件瘦身或所有插件功能测试。
- 未验证 Android、iOS、WebGL、远程 CDN、网络热更新和正式发布环境。
- 当前构建工具面向 Windows64；其他平台需要新项目按目标接入。
