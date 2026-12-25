# 当前状态

更新日期：2026-11-10。此页是模板剥离与验证结果的唯一记录，测试通过范围不等于所有通用插件功能均已验收。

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

## 边界

- 模板提供通用服务和示例，不含具体游戏玩法，也不兼容旧游戏存档格式。
- 保留第三方依赖，未宣称完成独立 UPM 打包、全插件瘦身或所有插件功能测试。
- 未验证 Android、iOS、WebGL、远程 CDN、网络热更新和正式发布环境。
- 当前构建工具面向 Windows64；其他平台需要新项目按目标接入。
