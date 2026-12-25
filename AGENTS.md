# UnityFramework 协作约定

## 工作范围

- 先读根 README 和 `docs/STATUS.md`，再查实际源码；文档不能替代运行结果。
- `Framework` 放通用机制，`Game` 放业务和装配，编辑器代码放 `Assets/Editor`。
- 保护工作区已有改动。不自动提交、推送、回滚或创建项目备份。
- 本模板保留 `XFramework` 命名空间。移动资产须携带 `.meta`，保持 GUID。
- 保留第三方许可和供应商文档；项目说明统一维护在 `docs`。

## 修改与验证

- 生成文件从生成器修改并重生成，路径见 `docs/CONFIGURATION.md`。
- Lua 修改读 `docs/LUA.md`；源文件在 `Assets/Scripts/Lua`，不直接改导出副本或 XLua 生成绑定，不导入参考工程业务类型。
- 包版本以 `Packages/manifest.json` 与 `packages-lock.json` 为准。不要恢复旧内网 registry。
- 当前使用 Unity 默认程序集；恢复 asmdef 前先处理 firstpass 插件依赖，不能仅为整理目录加 asmdef。
- 日常脚本修改只做 Unity Refresh、编译和 Console 检查；需要时简单运行改动对应的功能。
- 不主动全量回归、不主动打包；只有用户明确要求打包构建时，才执行一次对应回归。纯文档修改不运行 Unity。
- 使用 Unity MCP 时先列实例并锁定当前项目。Pipeline 总是指定当前项目绝对路径。
- 验证中不触碰正式存档；存档检查使用项目 Temp 下的独立目录。
- 改动影响启动、资源或构建时更新相应文档与 `docs/STATUS.md`，只记录实际完成的验证。

## 文档

首页负责导航，各专题解释实现与操作；测试结果只写状态页。示例必须能对应现有文件和 API，不复制旧游戏的玩法假设、路径或验证结论。
