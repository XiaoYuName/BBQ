# 架构说明

## 层次

```text
Game/Bootstrap/GameManager
  ├─ Addressables 初始化
  ├─ LanguageManager → ResolutionManager
  ├─ AudioManager → LubanManager → UISystem → SaveGameManager
  └─ PlayerInputManager → LuaManager → Ready → 新项目业务

Framework
  ├─ Addressable：资源引用、实例池、场景加载
  ├─ Basic / UI：UIBase、页面配置、分层、取消输入关闭栈
  ├─ Audio / Input / Resolution / Localization
  ├─ Save：存档槽、序列化与持久化
  ├─ Lua：共享 LuaEnv、加载、生命周期与 C# 桥接
  └─ Data / Utilities：Luban 加载、通用工具

Editor → 配置生成、构建、回归检查
Game/Generated ← Luban、Key 与 XLua 生成器
Scripts/Lua ← Main、Core、UI 基类与 Game 示例
```

## 启动与退出

Root 的 GameManager 是常驻根节点，管理器作为子节点一起跨场景保留。重复实例在 Awake 中退出；初始化任务缓存后可以重复等待。服务依次初始化，完成后设置 `IsReady` 并触发 Ready。

退出时按初始化逆序释放，重复 Release 无副作用；取消生命周期令牌，停止输入与音频，释放 UI 与资源缓存。初始化失败记录 `InitializationError` 并执行已经登记服务的清理。异步业务仍需自行使用销毁令牌，不能依赖忽略异常的 `.Forget()`。

## 资源所有权

`AssetsManager.LoadAssets*` 每次获取一个引用，调用方需要配对 `FreeAsset`。多个调用共享缓存加载器；同步加载复用已有 Addressables 句柄。回调与协程在开始执行前登记引用，以允许回调中归还资源。

实例使用 `Instantiate` / `FreeGameObject` 复用，使用 `ReleaseGameObject` 永久释放。`ReleaseAll` 仅用于整套框架退出。池会跳过已经被外部销毁的对象，重复回收不会重复入池。

UISystem 保存每个页面的预制体引用；并发请求在创建阶段合并为同一个页面实例，多余的加载引用被归还。未找到页面时返回 null，调用者应检查结果。

UI 配置与 UIKeys 均来自 Luban 的 UIPageData 表。UISystem 先异步预载 JSON，再复用 LubanManager 的表缓存。退出时先释放 UISystem，再清空 Luban 表缓存并归还对应资源引用；只释放实际加载过的表。

LuaManager 在 Ready 前启动，退出时先于其他服务释放。LuaBehaviour 共享环境，但各自持有实例表和生命周期委托；关闭环境前统一解绑。Lua 资源在初始化时异步预载并释放 Addressables 句柄，require 使用字节缓存。详见 [Lua 开发](LUA.md)。

编辑器默认走 AssetDatabase，Player 始终走 Addressables。两条路径都必须验证，不能用本地模式成功证明资源已正确打包。

## 程序集与命名空间

当前使用 Unity 默认程序集。部分原有插件位于 `Plugins`，编译为 firstpass，直接恢复 Framework asmdef 会产生依赖边界问题。目录已经分层，但本轮不声称完成了独立 UPM 包或完整程序集拆分。

`XFramework` 是保留的框架命名空间，不再代表旧游戏。LubanManager 的生成 partial 部分放在 Game/Generated，与基础加载机制分开维护。业务存档可通过 GameSaveData partial 扩展。
