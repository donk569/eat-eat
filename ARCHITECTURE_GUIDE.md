# 架构接入指南

## 在现有结构里接功能

| 要接入 | 放置位置 | 验证切片 |
| --- | --- | --- |
| 吞噬体型、成长或淘汰规则 | `Scripts/Domain/<能力>/`，纯 C# | 用 EditMode 覆盖正常路径、非法值和阈值。 |
| 开房、加入、开始/结束对局 | `Scripts/Application/<能力>/` | 用替身端口验证顺序、取消和失败状态。 |
| NGO、Relay、输入设备、数据读写 | `Scripts/Infrastructure/<能力>/` | 同时验证实际 SDK 回调、失败、释放和重复调用。 |
| UI、镜头、怪物反馈 | `Scripts/Presentation/<能力>/` | PlayMode 检查事件绑定、销毁解绑和本地拥有者差异。 |
| 接线、构建入口与配置 | `Scripts/Bootstrap/`、`Config/`、`Scenes/` | 用 Bootstrap 真入口及 Windows 构建验证。 |

表内目录相对于 `Assets/EatEat/`。有真实资产或代码时新增子目录，保留 Unity 生成的 .meta。通过 asmdef 声明所需访问，优先复用现有程序集。如果用例需要新 SDK，先定义 Application 端口，Infrastructure 实现，Bootstrap 传入。公开事件尽量携带状态或对象标识，使用已定义的生命周期进行退订。

## 可直接复用的入口

- `GameBootstrap` 接收 StartupConfig 和 FoundationPanel。运行一次后创建 NGO 会话和 LocalSceneLoader。外部流程从组合根获得端口，UI 接受端口与回调。
- 使用 `INetworkSession.StartHost/StartClient/Stop`。Start 返回启动请求是否提交，连接完成以 `Changed` 状态 `Connected` 为准。通过 `Changed` 同步显示 Hosting、Connecting、Connected、Stopping 和 Idle。
- 场景读取 `await ILocalScenes.SetLoadedAsync(buildPath, isLoaded)`。调用方观察最终是否加载，按钮等待未完成操作，且保持 Bootstrap 活动。多人场景另接 Host 的 NGO 场景同步机制，避免用本地 Loader 伪造跨客户端加载。
- 架构验证输入仅接 uGUI InputSystemUIInputModule。增加移动时为玩家创建 InputActionAsset 和动作映射，绑定只在本地拥有者启用。传给 Host 的数据用明确用例与校验。
- 新增网络 Prefab 时在 Config 下的 NetworkPrefabs 列表登记，复用一个 NetworkManager，先在独立端验证，再扩展到两台物理电脑。只需要玩家同步时，用开发 Prefab 与临时配置验证，别把临时数值提交为正式玩法。

## 故障排查入口

| 症状 | 第一处证据 | 继续检查 |
| --- | --- | --- |
| Play 没有 Ready | Console 的 `[EatEat/Bootstrap]` | 启动场景、Config、面板字段、唯一 NetworkManager |
| 场景切换失败 | `[EatEat/Scenes]` | Build Settings 路径、当前活动场景、是否已有转换 |
| 启动失败或连接一直等待 | `[EatEat/Network]` 和 NGO/UTP | IPv4:port、Host 监听地址、端口占用、防火墙、拒绝原因 |
| 域重载后 MCP 不通 | 读取实例列表和 `/health` | 确认项目根目录；有多个实例时固定 Eat!Eat 后再修改 |
| 配置回到默认值 | `[EatEat/Config]` | persistentDataPath 下 schema 和权限，SO 必须能提供合法默认值 |

新功能交付前查受影响的契约、配置资产、场景与 Prefab。验收与文档同步见 PROJECT_RULES。
