# Eat!Eat

Eat!Eat 是一款面向 Windows 的 3D 多人怪物吞噬竞技游戏。当前分支提供 Unity 基础架构与本机联机验证入口。玩法范围见 [GAME_DESIGN.md](GAME_DESIGN.md)。

## 打开工程

1. 安装 Unity `2022.3.62f3c1` 及 Windows Standalone 支持，运行 `git lfs install` 后检出分支并执行 `git lfs pull`。
2. 在 Unity Hub 添加仓库根目录，等待 Package Manager 和脚本编译结束。工程启用了 Input System 原生后端。
3. 打开 `Assets/EatEat/Scenes/Bootstrap.unity` 并进入 Play。用 **Toggle Diagnostics** 加载和卸载验证场景，用 **Host**、**Client**、**Stop** 验证本机网络会话。默认端点为 `127.0.0.1:7777`。
4. 在 **Window > General > Test Runner** 运行 EditMode 和 PlayMode。独立进程验证步骤和结果见 [TEST_REPORT.md](TEST_REPORT.md)。

## 继续开发

从 [AGENTS.md](AGENTS.md) 和 [PROJECT_RULES.md](PROJECT_RULES.md) 进入。先读 [PROJECT_STATUS.md](PROJECT_STATUS.md) 和 [TASKS.md](TASKS.md)，再用 [TECHNICAL_DESIGN.md](TECHNICAL_DESIGN.md) 与 [ARCHITECTURE_GUIDE.md](ARCHITECTURE_GUIDE.md) 接入模块。美术交付见 [ART_GUIDE.md](ART_GUIDE.md)。
