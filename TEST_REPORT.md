# 基础架构验收

执行日期 2026-11-29，Windows 11 桌面，Unity `2022.3.62f3c1`，目标 `StandaloneWindows64`。

| 核验项 | 结果 | 证据 |
| --- | --- | --- |
| Unity 项目与 MCP | 通过 | MCP 返回项目根 `D:/unity/Eat!Eat`，实例 `Eat!Eat@181f305ee48274f9`。导入和重启后重新连接。Bootstrap 场景在真实编辑器内打开。 |
| Blender MCP | 通过 | 初次 `127.0.0.1:9876` 无监听。本机 Blender 5.0.1 的已安装插件运行后读取实际场景元数据。 |
| 编译与程序集 | 通过 | 五个运行时和两个测试程序集生成。最新 Unity Console 错误查询返回 0。 |
| EditMode | 16 通过，0 失败，0 跳过 | NGO 人数边界、端点格式、JSON 替换与回退、构建入口和诊断场景。最终任务 `55e8da36d1ed4ed39ef1bafb491aad67`。 |
| PlayMode | 3 通过，0 失败，0 跳过 | 启动面板调用实际场景装卸，拒绝非法路径和并发转换，重复启动和关闭 Host。最终任务 `8e840ac6ce514d0e8b46387d81c2b9fa`。 |
| Windows 构建 | 通过，0 错误，0 警告 | Development Win64 构建报告 `build-99c0c8a007`，产物 `Builds/Foundation/EatEat.exe`，约 103.73 MB 含运行数据。 |
| Direct3D 11 Player | 通过 | `Logs/FoundationD3D11.log` 确认 Direct3D 11.0 和 `[EatEat/Bootstrap] Ready.`，日志未出现 Shader 或运行异常。 |
| NGO 独立进程 | 通过 | 一个 Host、四个独立 Client 向 `127.0.0.1:17777` 发送加入请求。三个 Client 进入 Connected，Host 记录 4 人，剩余 Client 收到 `Session full.`，结束 Host 进程后三个已连接 Client 回到 Idle。 |
| Git LFS 与资产 | 通过 | LFS 本地钩子已安装，`.blend` 和 `.fbx` 规则实测命中。新增 Unity 文件均有 .meta，初始模板场景、教程及资源 GUID 保留。 |

## 复验步骤

1. 在 Unity 打开 Bootstrap，确认 Windows 64 位目标。打开 Test Runner 运行 `EatEat.Tests.EditMode` 和 `EatEat.Tests.PlayMode`。
2. 通过 Build Settings 勾选 Development Build，构建启用的 Bootstrap 和 Diagnostics 场景，例如输出到 `Builds/Foundation/EatEat.exe`。
3. 在项目根运行以下命令。端口被占用时用 `-Port` 选择空闲端口。

```powershell
& './Tools/Test-LocalNetwork.ps1' -Player './Builds/Foundation/EatEat.exe' -Port 17777
```

最终独立进程记录在 `Logs/NetworkSmoke/54dded0c48d24314b247d93b95aa5c1b/`。脚本使用 `-nographics`，此模式下 URP 会输出 Null GfxDevice 的 shader 提示。图形启动由独立的 Direct3D 11 验证覆盖。构建和日志不入库。

待后续验收为两台不同网络的电脑通过房间代码联机、玩家对象与玩法状态同步、迟加入、重连、正式 UI 与玩法整局回归。
