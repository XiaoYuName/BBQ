# 开发规范

Lua 业务入口、UI 基类、组件注入与生成绑定集中说明在 [XLua 与 Lua 开发](LUA.md)。C# 业务放 `Scripts/Game`，Lua 业务放 `Scripts/Lua/Game`，共用框架服务和资源所有权规则。

## 业务边界

Framework 提供机制，不直接打开游戏首页、创建角色、发放金币或切换玩法。新业务在 Game 中装配。新增服务实现 `IGameInitialized`，由 GameManager 按依赖顺序初始化并逆序释放。

序列化字段改名使用 Unity 的迁移属性；移动脚本和资产携带 `.meta`。不直接修改第三方源码来适配业务。生成文件修改其来源后重生成。

## UI

1. 自定义页面继承 `UIBase`，在 `Init` 绑定自身事件。
2. 预制体放到 Addressable 资源目录并登记地址，在 `DataTables/Datas/UIPageData.xlsx` 填唯一 PageID、完整 PagePath 和层级。
3. 从 `Luban/配置生成工具`（F6）执行“一键生成配置”，通过 `UISystem.Instance.OpenUI<T>(UIKeys.页面ID)` 打开。
4. 需要 Esc/右键关闭时开启表中的 `isMouseRightHide`，生成后的 C# 属性为 `IsMouseRightHide`。

`Init` 不负责主动打开其他玩法。异步加载失败可能返回 null。常驻 UI、HUD 的排除名单在 UISystem Inspector 配置，模板默认空。关闭/销毁页面应清理事件、Tween、取消令牌和自己申请的资源。

## 输入

输入定义在 `Assets/Settings/Input/PlayerInputActions.inputactions`，生成的 C# 同目录。PlayerInputManager 管理动作启停；场景不再额外挂第二份 PlayerInput 组件。

Esc/右键首先关闭 UI 栈顶。已消费取消输入的订阅者调用 `ConsumeCancelInput()`，剩余情况通过 `OnEscUnconsumed` / `OnRightClickUnconsumed` 接入业务。订阅与反订阅必须成对。

## 存档

SaveGameManager 的 CreateUser、Load、Save、SaveUser、DeleteUser 只处理存档，不切界面。Save 保存当前槽，而非列表第一项。没有活动槽时抛出明确异常；业务应在 UI 层处理并提示。

每个槽为 `persistentDataPath/GameSaveData/slot-{id}.json`，同一文件包含 Summary 和 Data。写入临时文件并刷新到磁盘，然后原子替换；已有文件保留 `.bak`。摘要从槽文件扫描得到，不维护容易与正文失步的另一个索引。

坏档和不支持版本会被拒绝，读取失败不替换当前会话；不会静默生成新档覆盖旧文件。本模板不迁移旧游戏的 `.scriptable` 存档。开发正式游戏后，应自行定义版本升级策略。

业务扩展 `GameSaveData` 的 partial 类型并实现 `ISaveable`。加载后由 LoadData 恢复，保存时由 SaveData 写入。注册后需要在销毁时调用 UnregisterSaveable；框架也会剔除已销毁的 Unity 对象。类型名反序列化关闭，不依赖程序集限定名。

## 异步与性能

优先等待初始化与加载结果，处理异常和取消。不要在每帧调用同步 Addressables 加载。缓存有明确拥有者，避免重复申请后只归还一次。

加权随机使用 64 位累计权重，避免多个大整数相加溢出；非正权重不参与抽取。列表 Shuffle 原地交换，不再建立数组副本。进一步优化应以实际 Profiler 数据为依据。
