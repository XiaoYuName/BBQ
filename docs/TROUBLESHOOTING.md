# 排障

| 现象 | 检查 |
| --- | --- |
| 编译报找不到类型 | 先看 Console 第一条错误；确认包恢复完成和 `.meta` 保留。不要恢复旧程序集定义掩盖依赖问题 |
| 欢迎页停留在初始化 | 查看 GameManager.InitializationError 与 Console；确认 Root 下所有框架管理器存在 |
| 本地模式成功，Player 缺资源 | 检查资源是否登记 Addressables、Key 是否完整、内容是否重新构建 |
| 页面返回 null | 检查 PageID、PagePath、UIBase 组件；配置为空是模板初始状态 |
| UI 不能点击 | 检查 EventSystem 的 InputSystemUIInputModule 动作引用、Canvas raycaster、遮罩是否挡输入 |
| 音频不响 | 空播放列表是默认状态；配置有效 AudioClip、Mixer 分组及音量后再验证 |
| 新增 2D 物体不碰撞 | 检查 Project Settings → Physics 2D 的碰撞矩阵与物体 Layer，模板已清除旧玩法屏蔽设置 |
| 语言索引越界 | 当前实现限制索引到有效范围；若语言列表空，先恢复 Locale 登记 |
| 存档读取失败 | 检查槽文件、Version 和 JSON 完整性。保留坏档排查，可人工检查 `.bak`，不自动覆盖 |
| Luban 导出失败 | 检查 .NET 8 Runtime、schema、数据格式及 BAT 退出码；不要继续生成依赖失败导出物的常量 |
| MCP 操作到另一个工程 | 重新读取 instances 并 set_active_instance，检查 UnityFramework 项目路径 |
| Pipeline 暂时断连 | 等待编译/Domain Reload 后重新 editor status；始终指定 --project-path |

编辑器缓存与生成文件不是源代码真相。需要排查问题时先保留 Console 原始错误和最小复现，避免同时升级依赖、改资源、改启动流程导致无法定位。
