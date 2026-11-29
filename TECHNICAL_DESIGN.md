# 技术设计

## 已接入环境

现有 Unity `2022.3.62f3c1`，URP `14.0.12`，常用 Windows 编辑模块已安装。Tests 用 Unity Test Framework `1.1.33`。Input System `1.19.0`、NGO `1.15.1`、Unity Transport `1.5.0` 写进 manifest 和锁文件。保留原有 MCP Git 包和锁定哈希、URP 资产、SampleScene、模板教程和标识。联网 SDK 与 Addressables 以后按 DECISIONS 接入。

## 运行时依赖

```mermaid
flowchart TD
  Bootstrap --> Infrastructure
  Bootstrap --> Presentation
  Bootstrap --> Application
  Infrastructure --> Application
  Infrastructure --> Domain
  Presentation --> Application
```

| 程序集 | 代码与职责 |
| --- | --- |
| EatEat.Domain | `SessionCapacity` 提供含 Host 的 4 席上限。纯 C#。 |
| EatEat.Application | `DirectEndpoint` 规范化直连 IPv4 和端口。通过 `INetworkSession`、`ILocalScenes` 定义外层使用的端口。纯 C#。 |
| EatEat.Infrastructure | `NgoNetworkSession` 适配 NGO/UTP，`LocalSceneLoader` 执行 Unity 加载，`StartupConfig` 与 `LocalPreferencesStore` 管理配置，`GameLog` 提供统一日志前缀。 |
| EatEat.Presentation | `FoundationPanel` 用 uGUI 展示状态、提交输入和连接意图。运行时场景使用 InputSystemUIInputModule。 |
| EatEat.Bootstrap | `GameBootstrap` 是组合根。验证 scene 引用，读取配置，创建网络和场景适配器，绑定面板。在销毁时释放网络适配器。 |

运行时程序集禁用自动引用，显式列出所需依赖。Domain 与 Application 同时设置 `noEngineReferences`。测试位于 `Assets/EatEat/Tests/EditMode` 和 `PlayMode`，使用独立 asmdef。

## 生命周期、场景与配置

Build Settings 首场景为 `Assets/EatEat/Scenes/Bootstrap.unity`。NGO 把根节点移到 DontDestroyOnLoad；面板和 EventSystem 随根保留，重复启动对象会被丢弃。Bootstrap 相机和光源跟随启动场景。验证场景 `Diagnostics` 按需 Additive 加载或卸载，不替换当前活动场景。加载器拒绝未启用的完整路径、重叠转换和卸载当前活动场景，异步完成后读取实际状态。

`Assets/EatEat/Config/StartupConfig.asset` 保存端点默认值、Host 监听地址和诊断场景路径。运行时配置读自资产，端点偏好读自 `Application.persistentDataPath/eat-eat-preferences.json`。JSON schema 1，校验失败回到 SO 默认值。写入先存同目录临时文件，再替换目标，防止中断留下半份 JSON。输入面板结束编辑时保存合法端点。CLI 验证使用临时参数，发布构建忽略该类参数。

## 网络

`StartHost` 使用 SO 配置的单一 IPv4 监听地址和面板端点里的端口，`StartClient` 使用客户端端点。当前默认监听 `127.0.0.1`。StartClient 进入 Connecting 后由 NGO `OnConnectionEvent` 的本机 ClientConnected 事件进入 Connected。Stop 进入 Stopping 并等待 NGO 清理后回到 Idle，断开与拒绝通过同一状态通路通知界面及日志。Host 接受自身并限制总人数为 4。审批回调先预留通过的席位，再等 NGO 应用响应，避免多条待处理审批超卖；过期或断开的预留会释放。`NetworkPrefabs.asset` 是显式列表。后续新增网络对象在这里登记。当前 PlayerPrefab 为空。

权威玩法尚待开发。NGO 场景管理默认关闭，Diagnostics 由每个进程本地加载。添加真实多人场景时通过 Host 用例接入 NetworkSceneManager，并同步升级场景、协议和迟加入验证。接入 Relay 时，在 Infrastructure 增加 UTP Relay 与房间服务的配置适配，复用 NGO 生命周期与领域容量规则。
