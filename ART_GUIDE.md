# 美术资源交付规范

## 风格与评审

作品采用风格化 3D 卡通、自然与少量奇幻环境，配合卡通和现代结合的 UI。怪物强调可爱轮廓、可辨识面部和组合式成长。先提交风格基准、正侧视、材质与色板及成长对照图，登记 DECISIONS 后再批量制作。动效和音效应帮助识别吞噬、成长、被吞噬与胜利。

## 文件放置与命名

游戏资源按资产类别和功能归档到 `Assets/EatEat/Art/<类别>/<功能>/`。场景与配置分别用 `Assets/EatEat/Scenes/` 和 `Assets/EatEat/Config/`。可编辑源文件和授权凭证放项目根 `ArtSource/<功能>/`，按需要创建目录，Unity 导入文件放 Assets。Prefab 放 `Assets/EatEat/Prefabs/<功能>/`。以 `SM_`、`SK_`、`MAT_`、`T_`、`AN_`、`PF_` 配合 PascalCase 描述性命名，例如 `SK_Monster`、`AN_Monster_Idle`。第三方资源保留来源、版本、许可和所要求的署名，避免未审查的大包全量导入。

## Blender 到 Unity

1. 使用公制米。Unity 以 1 单位约等于 1 米。清理重复面、未使用顶点、材质槽和隐藏的导出对象。先做尺寸、朝向和原点校验，站立角色原点放脚底中心。验证 Unity 中 +Y 向上，正面符合项目 +Z 约定。
2. 导出以选中对象为范围的 FBX，记录 Blender 版本、单位、轴转换和 Bake Animation 选项。先用参考尺寸方块或已知骨长检查缩放。角色采用 Generic Rig，确认导出骨骼根、绑定姿势、权重、动画范围和约定的 Root Motion 模式。禁用非必要末端骨，切分 Idle、Move、Eat、Chew、Grow、Defeated、Win，明确循环状态。
3. 导入后检查模型 Scale Factor、法线、切线、Collider、骨架、剪辑、材质引用。按用途选择 Mesh Read/Write 和压缩，只有需要运行时读取时启用 Read/Write。动态遍历用简化碰撞代理，渲染网格和命中判定分开。
4. 材质使用 URP Lit 或获准的 Shader Graph，限制材质槽及额外 pass。颜色贴图通常使用 sRGB，数据贴图线性，法线标为 Normal Map。世界贴图开启合适的压缩和 Mip Maps，UI 按实际显示尺寸和透明度选择设置。贴图大小依据屏幕占比、显存和 Profiler 确认。
5. 在 Prefab 中保存 Renderer、Animator、视觉挂点和组件引用。碰撞与权威尺寸由玩法配置和运行态给出。表现使用子层可替换部件及分阶段缩放。提交前在目标 URP 场景核对朝向、阴影、材质、动画、首次加载、运行时视觉和操控反馈，记录导入截图与性能采样。

替换资源在 Unity Project 窗口移动，或连同原 `.meta` 移动。替换网格前检查 Prefab Override、Animator、边界、挂点、材质映射和网络注册引用。大二进制文件按 `.gitattributes` 走 LFS。AI 资源同样记录来源、生成或改造过程和实际导入验证。
