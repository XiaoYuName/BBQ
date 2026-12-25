# XLua 与 Lua 开发

## 接入范围

参考 Nikke 的 XLua、Lua 入口、组件桥接和 UI 基类，保留可复用的分层方式。当前模板使用 `XFramework`，Lua 中通过 `CS.XFramework.LuaBridge` 调用 C#；没有导入角色、关卡、抽卡、奖励、背包及旧 UI 流程。

运行时与原生库成对取自参考仓库，来源 HEAD 为 `c09f65795e8914063e8c5ad63e361dd0acc2d70b`。参考源码的版本标记与旧 CHANGELOG 不完全一致，因此不将其冒称为当前官方最新版。本轮实际运行版本见 [状态页](STATUS.md)。后续升级应一起替换 XLua C# 源码、平台原生库并重新生成绑定。

## 目录

| 目录 / 文件 | 用途 |
| --- | --- |
| `Assets/XLua/Src` | XLua 运行时和原有代码生成器 |
| `Assets/XLua/Resources/xlua` | XLua 自带协程工具 |
| `Assets/Plugins/XLua` | 分平台原生插件 |
| `Assets/Scripts/Framework/Lua` | LuaManager、LuaRuntime、LuaBehaviour、加载器和桥接 |
| `Assets/Scripts/Lua/Main.lua` | 新项目 Lua 入口 |
| `Assets/Scripts/Lua/Core` | Class 与 EventBus |
| `Assets/Scripts/Lua/UI/Base` | UnityObject 与 UIBase |
| `Assets/Scripts/Lua/UI/UISystem.lua` | 已加载 GameObject 的 Lua UI 装配和显隐 |
| `Assets/Scripts/Lua/Game` | 可删除的业务示例，新 Lua 业务放这里 |
| `Assets/AddressableAssets/Local/Lua` | 自动导出的 `.lua.txt`，不要直接修改 |
| `Assets/Editor/Lua` | 导出、语法检查、绑定配置与构建校验 |
| `Assets/Scripts/Game/Generated/XLua` | 生成的委托、桥接、link.xml；随 Git 提交 |

Lua 源文件和生成文件对应的 `.meta` 都要保留。Lua 文件采用 UTF-8，模块名由英文字母、数字和下划线组成，大小写必须一致。统一写 `require("UI.Base.UIBase")`；加载器兼容 `/` 分隔，但同一工程不要混用两种 require 名称，以免 Lua 的模块缓存重复创建实例。

根目录 `.luarc.json` 为使用 Lua Language Server 的编辑器提供 Lua 5.3、模块搜索路径和 XLua 全局名配置；它不自动安装编辑器扩展，也不参与运行时加载。

## 启动与加载

Root 的 GameManager 依次启动 Addressables、语言、分辨率、音频、UI、存档、输入，然后初始化 LuaManager，最后发送 `Ready`。LuaManager 是常驻根节点的子节点，共享一个 LuaRuntime/LuaEnv。重复等待初始化不会创建第二个环境。

`LuaManager.useEditorSources` 默认开启：编辑器从 `Assets/Scripts/Lua` 读取源文件，修改后重新进入 Play 即可。关闭该选项会走与 Player 相同的 Addressables 预载路径；Player 总是走此路径。此选项独立于 AssetsManager 的编辑器加载模式。

导出资源使用完整 Assets 路径作为地址，统一标记 `lua`，放入 Addressables 默认本地组。初始化先异步获取带标签的 TextAsset，再复制脚本字节并释放句柄。后续同步 `require` 直接从字节字典读取，不在 require 中调用 WaitForCompletion。此模板尚未提供 CDN 下载、版本更新、加密、补丁合并或运行中的模块热替换。

`HOTFIX_ENABLE` 未开启，当前没有配置 C# 方法注入的构建链；本轮接入的是 Lua 逻辑脚本与 C# 互调。

`Main.lua` 必须返回表，支持以下可选函数；入口采用点调用，不自动传入 self：

```lua
local Main = {}

function Main.Init()
    CS.XFramework.LuaBridge.Log("My game starts here")
end

function Main.Update(deltaTime)
    -- 每帧逻辑；也可提供 FixedUpdate / LateUpdate。
end

function Main.OnMessage(topic, value)
    -- C# 的 LuaManager.Publish(string, int) 示例入口。
end

function Main.Shutdown()
    -- 取消全局事件、定时器和 C# 回调订阅。
end

return Main
```

欢迎页按钮会通过 `Publish("template.click", clickCount)` 发送消息，由 Lua EventBus 处理并打印次数。欢迎页上另有 `Game.ExampleBehaviour`，演示共享环境中的组件实例。

## Lua 组件与 UI

在 GameObject 上添加 `LuaBehaviour`，设置 Module Name，例如 `Game.ExamplePanel`。框架就绪后自动绑定；也可以通过 `LuaBridge.Bind(gameObject, module)` 显式绑定。Lua 模块必须返回可调用的 Class，构造器接收 GameObject。

```lua
local class = require("Core.Class")
local UIBase = require("UI.Base.UIBase")
local MyPanel = class(UIBase)

function MyPanel:Awake()
    self:Listen(self.button, function()
        self.label.text = "Hello Lua"
    end)
end

return MyPanel
```

Inspector 的 Injections 中配置 `button` → Button、`label` → TMP_Text。注入在构造器之后、Lua Awake 之前完成，因此在 Awake 中使用注入字段。名称须唯一，不能占用 `gameObject` / `transform`。已有可直接参考的 [ExamplePanel](../Assets/Scripts/Lua/Game/ExamplePanel.lua)。

LuaBehaviour 转发 `Awake`、首次 `OnEnable`、`Start`、`Update(deltaTime)`、`FixedUpdate(deltaTime)`、`LateUpdate(deltaTime)`、`OnDisable`、`OnDestroy`。组件方法采用冒号调用、接收 self。对象先激活再绑定时，绑定流程也会补上首次 OnEnable。

`UIBase:Listen` 保存按钮回调清理函数，`OnDestroy` 中逐个解除；`AddCleanup` 可登记其他清理。覆盖 OnDestroy 时必须调用父类实现。Class 的子类构造器也应显式调用 `MyPanel.super.ctor(self, gameObject)`，不要在类表上共享可变实例数据。

Lua 的 UISystem 只管理已经加载的 GameObject：`Attach(name, go, module)`、`Open(name)`、`Close(name)`、`Detach(name)`。它不替代 C# UISystem 的页面配置和 AssetsManager 的资源所有权。Detach 解除 Lua 绑定；资源加载方负责关闭界面、归还或销毁 GameObject。

## 释放顺序

GameManager 逆序释放服务，因此 Lua 先于输入、UI、资源系统退出。LuaRuntime 先解绑所有 LuaBehaviour，再执行 Main.Shutdown，清空 C# 委托和 LuaTable，最后关闭 LuaEnv。对象销毁、手动 Unbind 和框架退出均使用同一清理路径。

如果提示 `try to dispose a LuaEnv with C# callback!`，说明业务仍有 C# 事件或委托持有 Lua 函数。定位并取消订阅，不能注释掉 XLua 的存活回调检查。不要在环境释放后使用 LuaTable/LuaFunction，也不要在工作线程调用该环境。

## 生成、导出和构建

| 修改内容 | 操作 |
| --- | --- |
| 仅修改 Lua | 编辑器源码模式重新进入 Play；需要资源模式/构建时执行 Export Lua Sources |
| 增删 Lua 文件 | 执行 Export Lua Sources，同步删除旧导出文件并登记新地址 |
| 新增 Lua 调用的 C# 类型 | 在 `XLuaGenConfig` 配置 LuaCallCSharp 或 ReflectionUse，重新 Generate CSharp Bindings |
| 新增 C# 接收的 Lua 委托签名 | 加入 CSharpCallLua，重新 Generate CSharp Bindings，并等待 Unity 编译结束 |

菜单均位于 `Tools/UnityFramework/Lua`：

- `Check Lua Syntax`：只编译 Lua 文本，报告语法错误，不执行业务入口。
- `Export Lua Sources`：语法检查后导出 `.lua.txt`、清理过期生成文件、设置 Addressables 地址和标签。
- `Generate CSharp Bindings`：调用 XLua 生成器，输出当前模板的包装和 link.xml。

模板只为小型 LuaBridge 生成 C# 包装；常用 Unity/UI 类型通过 ReflectionUse 生成裁剪保留配置。高频交互类型可加入 LuaCallCSharp。增加业务接口时不要把整个旧游戏程序集批量开放给 Lua。

Windows 一键构建在 Addressables 内容构建前自动导出 Lua，绑定仍需提前生成并等待编译。直接通过 BuildPipeline/Pipeline 构建时，预处理器会检查导出是否最新、绑定是否存在；失败会中止，避免带入过期 Lua。编辑器可运行不代表 IL2CPP 裁剪、AOT 委托或原生插件已经通过 Player 验证。日常只做编译与必要局部确认，明确打包时再按 [构建流程](BUILD_AND_TEST.md) 回归一次。

## 平台与第三方来源

已复制 Nikke 的 Windows x64、Linux x64、macOS Intel/ARM64、Android ARMv7/ARM64、iOS 原生文件，并修正旧导入设置中 DLL/SO 的跨平台误勾选。仅本机 Windows 编辑器已实际运行；其他平台文件的存在不等于发布验收。未接入 Windows x86、UWP 或 WebGL 原生库；目标平台需要相应库和独立构建验证。

保留 XLua 源文件版权头，并补充上游 [LICENSE.TXT](https://github.com/Tencent/xLua/blob/master/LICENSE.TXT)，仓库内副本在 `Assets/XLua/LICENSE.TXT`。没有复制 Nikke 的已生成业务绑定、旧导出 Lua、副本游戏资源和编辑器 Report 上报脚本；源代码唯一功能修正是恢复 LuaEnv.Dispose 的存活回调保护。具体清单与来源校验值记录于 `Assets/XLua/ImportManifest.json`。
