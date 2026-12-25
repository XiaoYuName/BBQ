# UnityFramework

面向新工程的 Unity 6 / URP 3D 模板。提供透视相机、3D 灯光、天空盒与基础场景，包含资源加载与对象池、UI、音频、输入、本地化、存档、Luban、XLua / Lua 框架和 Windows 构建工具。业务入口与通用代码分开维护。

Unity 版本以 [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) 为准，当前为 **6000.4.8f1**。Unity MCP 与 Unity Pipeline 已作为项目依赖保留。模板不包含具体玩法，打开 Root 场景即可运行欢迎页。

## 模板分支

- `Framework` 提供 2D 模板。
- `codex/framework-3d` 提供 3D 模板。

使用 3D 模板时，克隆 `codex/framework-3d` 分支。

## 开始使用

1. 通过 Git 创建新仓库或复制受版本控制的文件；不复制 `Library`、`Temp`、`Logs`、`Build` 和本机设置。
2. 用对应版本 Unity 打开项目，等待包恢复和编译完成。
3. 打开 `Assets/Scenes/Root/Root.unity`，点击 Play，查看地面、立方体与球体的光照和阴影，等待 `Framework ready`，点击 `TEST UI INPUT` 检查响应。
4. 修改项目名称、公司名和应用标识，在 `Assets/Scripts/Game` 接入业务。

首次包恢复需要访问 Unity 包源和 manifest 中的 Git 地址。Git 包固定到本轮实际安装的提交；升级时同时更新 manifest 与 lock 文件。

## 文档入口

| 需要做什么 | 文档 |
| --- | --- |
| 从模板创建新工程 | [新工程接入](docs/GETTING_STARTED.md) |
| 理解目录、启动顺序与依赖 | [架构说明](docs/ARCHITECTURE.md) |
| 添加 UI、存档、输入与业务代码 | [开发规范](docs/DEVELOPMENT.md) |
| 了解日常修改、构建与交付顺序 | [工作流程](docs/WORKFLOW.md) |
| 管理资源、音频、本地化与 Luban | [配置与资源](docs/CONFIGURATION.md) |
| 使用 Lua 开发、组件桥接与生成绑定 | [XLua 与 Lua 开发](docs/LUA.md) |
| 运行回归和 Windows 构建 | [构建与验证](docs/BUILD_AND_TEST.md) |
| 使用已安装的 MCP 和 Pipeline | [Unity 自动化工具](docs/MCP_PIPELINE.md) |
| 查看本轮剥离与验证边界 | [当前状态](docs/STATUS.md) |
| 排查启动与资源问题 | [排障](docs/TROUBLESHOOTING.md) |
| AI 协作规则 | [AGENTS.md](AGENTS.md) |

## 仓库内容

| 目录 | 职责 |
| --- | --- |
| `Assets/Scripts/Framework` | 可复用运行时模块，不放具体游戏玩法 |
| `Assets/Scripts/Game` | 模板装配入口、可删除示例 UI、生成代码；新业务放这里 |
| `Assets/Scripts/Lua` | Lua 入口、通用基类和 Lua 业务示例 |
| `Assets/Editor` | 代码生成、配置编辑、构建与模板回归工具 |
| `Assets/AddressableAssets` | 资源与配置；`Remote` 目录默认仍按本地包加载 |
| `Assets/Scenes`、`Assets/Settings` | 启动场景与渲染、输入、语言配置 |
| `ExcelTool/LubanTools` | Luban 可执行工具、schema 和通用示例数据 |
| `Assets/Plugins`、`Assets/Live2D`、`Assets/Packages`、`Assets/MagicaCloth2` | 第三方依赖，包含 Magica Cloth 2 2.18.5，供应商许可与说明随库维护 |
| `docs` | 当前模板的唯一项目文档目录 |

验证结果统一记录在状态页，首页不重复维护测试数字。生成代码与 `.meta` 随源码提交；本机缓存、日志、构建产物和会话凭据不入库。
