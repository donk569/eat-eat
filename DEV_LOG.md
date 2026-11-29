# 开发日志

## 2026-11-29 基础架构交付

- 读取完整总需求和本次架构范围。检查原始 URP 工程、唯一模板场景、Packages、项目设置及 Git 环境。受保护内容保存于 `main` 的恢复提交 `6e7988e`。
- Unity MCP 先验证根路径和编辑器状态，安装 Input System 后授权范围内启用后端并重启该 Unity 编辑器。重启后重新接入并固定 Eat!Eat 实例。Blender 桥接最初无监听，定位已装的 Blender 5.0.1 和 BlenderMCP 插件，启动后通过场景查询验证。无项目美术源文件被创建或保存。
- 新增 `Assets/EatEat/` 的应用、领域、表现、基础设施及组合根，保存 Bootstrap/Diagnostics 场景、SO 和显式 NetworkPrefabs 列表。Unity 和 Burst 构建自动升级了部分旧模板序列化设置，保留其 GUID、模板场景和原始素材。
- 写入 Input System/NGO/UTP 及依赖锁。将配置持久化、场景装卸和网络状态接入真实运行入口。完成审批席位预留，避免待审批响应集中处理时超过四人。
- Windows 独立进程初次复现客户端已获准但面板卡在 Connecting。定位 NGO 1.15 在关闭场景同步时旧回调返回服务端 ID，通过 `OnConnectionEvent` 统一处理。重编译并复跑全部验收，三客户端连接、超员拒绝和 Host 异常退出均通过。
- 增补所有工程、策划、交接、资源、测试和已知问题文档。可重复网络验收命令位于 `Tools/Test-LocalNetwork.ps1`。本次改动使用 `feat: establish Unity project foundation` 记录于功能分支。
- 遗留 T-101 需要核实远程方案、版本迁移和费用，T-102 需要角色生成/同步，T-103 需要风格基准批准。协作以 AGENTS 与 TASKS 为入口。
