# 项目决策

以负责人明确确认的内容为正式决策。每次新增确认记录日期、范围、理由和取代项。以下需求来自本次项目总需求和任务指令。

| 编号 | 状态 | 决策 |
| --- | --- | --- |
| D-01 | 已批准 | Windows PC，第三人称，最多 4 人，优先双机远程，首版一种怪物和一座圆形岛屿。详见 GAME_DESIGN。 |
| D-02 | 已批准 | 玩家吞噬须满足攻击者体型至少为目标 1.2 倍及范围判定。Host 裁决成长、吞噬、淘汰及胜负。 |
| D-03 | 已批准 | Unity LTS、URP、C#、Input System、NGO Host、分层架构、SO 静态配置、JSON 本机数据、Unity Test Framework。Addressables 按需接入。 |
| D-04 | 已批准 | 2026-11-29 确认创建并推送私有仓库 `donk569/eat-eat`，采用 `main`、`feature/*`、Git LFS。 |
| I-01 | 当前实现 | 保留现有 Unity `2022.3.62f3c1`。先以本机 IPv4 回环和 UTP 证明启动和传输，保留模块边界供远程接入使用。 |
| I-02 | 当前实现 | 选独立 Bootstrap 与 Diagnostics 场景，旧模板 SampleScene 保留作参考。配置文件使用版本字段，保存最近提交的合法直连地址。 |
| I-03 | 当前实现 | Input System 重启后启用了 Both 兼容模式。Bootstrap 的 EventSystem 只配置 InputSystemUIInputModule。 |
| P-01 | 待确认 | 是否迁移到当前受支持的 Unity LTS。提交副本迁移、URP 和 MCP 回归、包锁及构建结果后再决定。 |
| P-02 | 待确认 | 房间代码与远程服务方案。优先评估匿名 Authentication + Relay。出现大厅查询、房间元数据或重连需求时评估 Lobby。若获准迁移 Unity 6，优先验证 Multiplayer Services SDK。记录区域接入、并发、流量和账户费用。 |
| P-03 | 待确认 | 体型度量、吞噬距离、增长曲线、阶段速度和奖励，及环境物品刷新参数。 |
| P-04 | 待确认 | 美术风格基准、怪物造型比例与成长分阶段表现。正式资产生产需由负责人确认风格基准。 |

Unity 官方文档把独立 Lobby、Relay SDK 列为弃用，并把 Unity 6 列为统一 SDK 安装前提。公开价目表列出 Relay 每月前 50 平均 CCU 和最多 150 GiB/月免费带宽上限，超额按区域计费。以接入时的账户条款、区域和控制台数据复核。 [SDK 安装](https://docs.unity.com/en-us/mps-sdk/install-and-upgrade) · [计费](https://docs.unity.com/en-us/mps-sdk/mps-billing) · [公开价格](https://unity.com/products/gaming-services/pricing) · [LTS 支持](https://unity.com/releases/unity-6/support)

已废弃方案目前为空。
