# 工程开发规范

适用于所有开发人员和智能体。项目负责人批准核心规范、重大技术决策、已确认的玩法及其变更。遇到冲突，依次核对负责人最近批准的决定、DECISIONS、领域正式文档、代码和 DEV_LOG。仍有歧义时暂停受影响的改动，并提交可执行选项、成本、影响与推荐方案。

## 开始与交接

1. 按 AGENTS 阅读正式文档和最新记录，核对 Git 分支、工作区、目标 Unity 项目及测试基线。
2. 对照 TASKS 写清任务编号、模块、文件归属、依赖及验收。遇到未提交修改先保留，选择合适的功能分支或经授权的隔离工作区。在修改重要资产前确认已有可恢复的 Git 提交或取得用户同意后的备份。
3. 先查现有入口、调用者和可复用模块。禁止另建同名服务、绕过 Host 决策或未审查删除其他模块的脚本、场景、Prefab 和配置。
4. 完成后运行相关测试和场景回归，记录实际证据，更新 PROJECT_STATUS、TASKS、DEV_LOG，及发生变化的设计、测试、决策和已知问题文档。交接写明状态、变更范围、运行命令、证据、Git 提交和下一件可开始的工作。

## C# 代码

- 类型、方法、属性、元素常量和事件用 PascalCase，接口用 `I` 前缀，参数、局部变量和私有字段用 camelCase。一个公开顶层类型通常对应一个同名文件，`MonoBehaviour` 和 `ScriptableObject` 必须和文件名一致。命名空间以 `EatEat.<Layer>` 起始，按能力加子命名空间。
- 默认最小可见性，使用 private 或 internal，API 和序列化字段按需开放。Inspector 字段用 `[SerializeField] private`。使用构造函数或序列化引用注入依赖。新增 API 先搜索调用点，明确输入、输出、事件语义、失败状态和线程约定。
- 用注释解释理由、外部约束和生命周期。序列化字段改名用 `FormerlySerializedAs` 并核验存量资产。禁止使用变化的对象名作为正式业务标识、忽略返回值、空 catch、广域吞异常和不受管理的静态可变状态。
- 可预期的无效输入在边界验证，给出可操作状态。初始化失败带堆栈记录并阻止半初始化继续运行。运行日志用 `GameLog` 的模块前缀。日志不得包含密钥、凭证、用户标识、完整网络载荷或刷屏的逐帧信息。
- Unity API 与 NGO 状态变更在主线程执行。异步操作返回 Task，调用者观察异常和结果。仅在 Unity 事件适配器使用有异常处理的 async void。长生命周期工作用取消或主控状态保证退出后回调安全。Unity 场景 AsyncOperation 一经启动须等待并核验最终状态。
- 协程用于帧序列或 Unity 生命周期内的等待。出口清理事件、Handle、CancellationTokenSource、Unity Object、Native 容器及其他 IDisposable。一处拥有释放权。订阅和退订成对，轮询要有终止条件。禁止用 Thread.Sleep、Task.Result 或 Wait 阻塞 Unity 主线程。

## 架构

- Domain 持有可独立验证的游戏规则与运行态模型，无 Unity 或外部服务依赖。
- Application 定义用例、跨模块流程及端口。高级流程负责协调领域规则与基础设施，网络 SDK 与资产对象留在外层。
- Infrastructure 负责 UTP/NGO、Unity 场景、文件、输入设备和资源加载适配。Presentation 负责 UI、镜头、动画、音效和输入意图。Presentation 访问 Application 或自己的表现组件。
- Bootstrap 是唯一组合根，接线并拥有外部适配器生命周期。新功能先选择层，设计数据和失败状态，再实现并测试 Use Case 或端口，最后在组合根接入运行时入口。跨模块使用端口调用、返回结果或绑定生命周期的有类型事件。禁止 Domain 或 Application 引用 Unity、UI 直接改 authority state、基础设施直接控制面板、循环程序集引用、全局服务定位器及通用全局事件总线。
- 变更核心契约、Bootstrap 生命周期、关键同步策略、保存格式或 asmdef 方向时，列出调用者、资产和迁移路径。影响多模块的重大变化先等负责人批准。局部实现可按已有契约迭代，旧配置须保留兼容或有迁移处理。

## Unity

- MonoBehaviour 用于场景绑定、消息桥接和表现。Awake 验证并建立引用，OnEnable/OnDisable 管理启停，OnDestroy 清理持有的订阅及适配器。运行时 Avoid 全局查找。测试和一次性编辑器工具可以按已知上下文查找组件。
- SO 保存设计数据。运行时以独立对象保存状态，JSON 保存版本化的本机设置或缓存。禁止修改共享 SO 来保存单局的网络状态。
- Prefab 保持小而可编辑，序列化依赖、视觉子层和需要 Override 的部分。改名前查引用，提交 Prefab/Scene/相关 .meta 和必要 Settings。改动 Inspector 未赋值项时给出明确错误，避免关键组件在首帧任意查找依赖。
- Bootstrap 是构建入口。局部场景使用 ILocalScenes 和 Build Settings 完整路径。同步场景走将来的 Host 控制流程及 NGO NetworkSceneManager。局部场景保持可独立装卸，避免重复 Camera、AudioListener、Canvas 和 EventSystem。
- 输入使用 Input System 的 Action Map，采样和设备适配进入 Presentation 或 Infrastructure。离散行为走事件，连续输入以帧采样。在需要物理时于 FixedUpdate 处理物理状态，在 Update 处理输入和非物理逻辑。事件可驱动时避免每帧查询，禁止高频路径中的无必要分配和 LINQ。
- 保持明确资源所有权。资源可在 Inspector 直接引用时优先用已有引用。对象频繁创建且 Profiler 确认开销后才引入池，归还前重置状态、取消订阅并清理视觉。网络对象池在 Host 管理 Spawn/Despawn 和 Prefab Handler。资源数量、下载和分包确有需求时，先评估 Addressables 与句柄生命周期。
- 性能结果记录场景、构建模式、设备、玩家数、CPU/GPU 时间、内存及带宽，采样后再确定预算。Windows 构建用于性能验收。

## NGO 网络

- 只通过 `INetworkSession` 启动或停止会话。由 Host 驱动生成、移动验证、房间容量、吞噬、成长、死亡和结算。客户端发意图，服务端获取框架提供的发送者身份，验证连接、所有权、状态、频率、距离、范围、冷却、数量及协议/数据版本。
- 本工程 NGO 1.15 使用 `[Rpc(SendTo.Server)]` 处理新请求。维护旧 `ServerRpc` 时沿用同一授权规则。使用接收参数中的发送者 ID，忽略客户端自报的身份及结果。必须支持非所有者调用时，显式校验目标权限。限额及失败日志按会话和请求类型记录，避免记录敏感内容。
- 权威持久值用有明确读写权限的 `NetworkVariable` 或已定义状态快照，默认服务器写入。瞬时视觉反馈用适当可靠性的 RPC 或本地事件。为迟加入和重连验证初始状态与订阅，避免把必要快照藏在仅触发一次的 RPC。
- Host 注册并 Spawn 网络 Prefab，在 OnNetworkSpawn 初始化依赖与同步订阅，在 OnNetworkDespawn 解绑。由 Host 调用 Despawn。客户端根据 ownership 只打开本地输入和镜头。连接、取消、拒绝、断线、Host 退出使用明确定义的会话状态，回退至可重新进入的入口。
- 协议消息限定大小及频率，连接审批检查席位和版本。开发回环仅验证基础 NGO 连接，正式远程引入服务身份、Relay 或等效机制，经双机测试后才可交付。

## 美术与资源

按 [ART_GUIDE.md](ART_GUIDE.md) 执行导入、命名、权属、动画、Prefab 和替换检查。已有资产 GUID 和许可证视为基础接口。改贴图、模型、Shader、骨骼或导入设置后检查所有受影响的 Prefab 和场景，记录 Unity 实际效果。大型二进制使用项目现有 LFS 规则。

## Git 与 GitHub

- 保持 `main` 可验证。功能使用 `feature/<name>`。在开始前查看 `git status --short --branch`、近几次提交和远端差异。同步分支前保护用户未提交改动。可验证的独立变更及文档一起提交，使用 `feat:`、`fix:`、`art:`、`test:`、`docs:` 或 `chore:` 前缀。
- 提交前查看 staged diff、Unity `.meta`、场景绑定和 LFS 跟踪，运行 `git diff --cached --check`。Unity 生成的 YAML 保留其序列化格式，新代码和文档修正空白问题。不要提交凭据、缓存、Unity Library、Logs、构建或用户设置。
- 从功能分支创建 PR，记录任务、风险和有作用的测试。分支审核和验收后由负责人决定是否合并。里程碑通过后从已验证的 main 提交打注释 Tag 并创建 GitHub Release，附构建、版本范围、测试和已知问题。
- 共享分支回滚优先通过 `git revert` 形成可审核提交。禁止未经授权强推、重写共享历史、删除分支、`reset --hard`、`clean -fdx` 或覆盖未提交的工作。历史 LFS 指针迁移和账单变化先提方案。

## 测试与故障排查

- EditMode 测纯领域规则及非法输入、边界值、旧配置和序列化。PlayMode 测加载、重复启动/关闭、事件清理、Inspector 引用与 Prefab 生命周期。Windows 开发构建验证正常入口。
- 联机至少一次独立 Host/Client 并记录各端日志。正式功能增加同机多客户端、两台不同网络 PC、四人上限、迟入、断线、Host 退出、重开和状态同步回归。把设备、版本、场景、步骤、期望、实际、随机种子和必要日志写入 Bug 记录。
- 检查 Unity Console 及构建日志，分类基线、第三方与项目错误。修复前重现并缩小问题，检查初始化、事件订阅、Unity 对象生命周期、NGO ownership 和配置来源。修复后重跑复现、关联主流程及既有测试，更新 TEST_REPORT、KNOWN_ISSUES 和 DEV_LOG。
- 只有具体验收条件有证据时标为 DONE。明确记录未执行、失败及阻塞状态。TASKS 使用 TODO、IN_PROGRESS、BLOCKED、DONE、DEFERRED。

## 文档权威与架构师职责

GAME_DESIGN 记录批准的玩法，TECHNICAL_DESIGN 记录真实实现，ART_GUIDE 记录美术制作方法，DECISIONS 记录批准与待确认，PROJECT_STATUS 只记录进展。引入改动后更新对应来源以及交接日志。逐次追加 DEV_LOG，链接可查的任务、测试和提交。写历史提交时用实际已存在的 SHA 或 Git 提交主题，不填尚未生成的哈希。

基础设施完成后，架构师在日常功能有难以解决的 Bug、核心边界变更或高级美术需求时接手。疑难 Bug 走复现、根因、方案、影响、修复、针对性与回归验证。高级美术资产先核对风格批准和交付规范，再通过 Blender、ImageGen 和 Unity 实际导入确认。核心架构变更先记录问题、原因、备选方案、影响、成本和推荐，等待批准。
