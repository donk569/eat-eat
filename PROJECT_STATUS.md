# 工程状态

更新于 2026-11-29。当前阶段为基础架构交付。后续重点是远程服务兼容性、房间入口和玩家同步切片。

| 项目 | 当前状态 |
| --- | --- |
| Unity 工程 | 现有 Unity 2022.3.62f3c1、URP 14 工程可打开与编译。Build Settings 起点为 `Assets/EatEat/Scenes/Bootstrap.unity`。 |
| 已完成 | 四层程序集及 Bootstrap、可交互诊断面板、异步局部场景、JSON + SO 配置、NGO Host/Client/Stop、四席审批、断开回退、EditMode/PlayMode、Windows 联机脚本。 |
| 网络验证 | Windows 独立进程在回环完成四席验证。满员拒绝、客户端真实 Connected、Host 进程退出后回到 Idle 均通过。 |
| 最新验收 | EditMode 16/16，PlayMode 3/3，Windows Development Build 0 错误 0 警告，Direct3D 11 启动通过。 |
| 版本记录 | `main` 模板基线 `6e7988e`。架构提交主题 `feat: establish Unity project foundation`，从 `feature/project-foundation` 接手。用 `git log -1 --oneline` 查询当前检出的精确提交。 |
| 环境与问题 | Unity MCP 与 Blender MCP 已实测。Unity 2022.3 兼容性及 MPS SDK 接入方案待决策；详见 KNOWN_ISSUES。 |
| 功能进展 | 当前没有进行中的正式玩法实现。双机远程、房间、角色同步、地图、吞噬、成长、淘汰、胜负、重开及正式美术列入后续阶段。 |

打开 [AGENTS.md](AGENTS.md) 恢复上下文。[TASKS.md](TASKS.md) 中 T-101 和 T-102 是下阶段网络与角色开发入口。验收详见 [TEST_REPORT.md](TEST_REPORT.md)。
