# 01 素材与课程材料审计

审计时间：2026-12-04
执行 Agent：Nova

## 1. 课程文档材料

| 文件 | 类型 | 关键内容 | 可读性 |
|---|---|---|---|
| 实验一指导书_原始文件.docx | 课程指导书 | 实验目标/要求、球员A/B结构、球参数（mass 0.4–0.5、Drag 0.3–0.5、初速 15–25 m/s）、FootCollider（SphereCollider IsTrigger=true 半径0.15）、教师版 SteeringForPursuit.cs 完整代码（含 head-on 点积分支） | ✅ 已读全文 |
| 实验报告模板_原始文件.docx | 报告模板 | 封面（姓名/学号/课程/实验名/序号/日期/实验室名）、三项评分（足球场角色动画素材使用/个体追随传球动画效果/报告撰写规范性）、正文骨架（目的/内容/要求/过程/收获） | ✅ 已读全文 |
| 实验一背景材料_课件.pptx | 69页课件 | Vehicle(9-13)、AILocomotion(12-13)、Steering(14)、Seek/Flee/Arrive/Pursuit(16-24)、群体行为、队列等 | ✅ 已提取全部69页文本 |
| 追随_Unity3D人工智能编程精粹节选.pdf | 教材节选 | Pursuit 预测位置、预测时间 T、点积判断 | ⚠️ 扫描版PDF，需OCR；本机无OCR引擎。核心算法（预测时间 T、futurePosition、head-on 点积）已由指导书中的教师版 SteeringForPursuit.cs 完整引用，内容一致 |
| 群聊与Unity版本信息截图.png | 版本信息 | 提供 Unity 2022.3.69f1 版本线索 | 已见（报告稿引用了该版本） |

## 2. 教师提供脚本（3份）

| 文件 | 职责 |
|---|---|
| Vehicle_教师提供.cs | 操控力合成：GetComponents<Steering>，weight 加权求和，ClampMagnitude(maxForce)，acceleration=force/mass |
| Steering_教师提供.cs | 抽象基类，weight 字段 + virtual Force() |
| AILocomotion_教师提供.cs | Vehicle 派生：CharacterController.SimpleMove、平面移动、朝向 Slerp、Animator isRun 布尔控制 |

## 3. 素材包内容盘点

### 3.1 足球运动员素材.rar（1.8 MiB）
- 路径：`Players/Player001/`
- 模型：`Character.fbx`（单个 FBX）
- **Rig**：`animationType: 3`（Humanoid 人形），`human: []`（**无内嵌 Avatar**，需 Unity 自动生成）
- **动画**：`clipAnimations: []`（**本 FBX 无内嵌动画片段**）
- 材质：boots / eye / eyes / gloves / head / kit / limbs / matSocks（8个 .mat + 对应贴图 PNG/JPG）
- 结论：**只有 1 个球员模型，无动画**。需复制实例 + 换球衣材质区分 A/B，动画需另找。

### 3.2 足球素材.rar（72 KiB）
- 路径：`Ball/Meshes/Ball/soccer_ball.fbx`
- Rig：`animationType: 2`（Generic），无动画，纯几何体
- 贴图：`Ball/Textures/Ball/soccer texture.bmp`
- 材质：`soccer texture.mat`
- 结论：足球模型可用。

### 3.3 足球场素材包.rar（74 MiB）
- 内含 `Soccer Players Stadiums Pack.unitypackage`（Asset Store 资源，含完整工程资产）
- 展开后资产根目录：`Assets/Soccer_Players_Stadiums/AssetBundleResources/`
- **动画**（`Animations/*.fbx`，约 70 个，关键项）：
  - 站立/Idle：`3D_stand.fbx`
  - 跑动：`3D_run.fbx`、`3D_dash.fbx`、`3D_walk.fbx`、`3D_back_run.fbx`
  - 踢球：`3D_instep.fbx`（脚内侧）、`3D_short_pass.fbx`（短传）、`3D_shot.fbx`（射门）
  - 停球/接球：`3D_ballstop.fbx`、`3D_trap.fbx`、`3D_trap_bust.fbx`、`3D_trap_turn_90.fbx`
  - 基础 Avatar：`Animations/_BaseAvater/PlayerBaseModel.fbx`、`PlayerBaseModel_h.fbx`
- **球场**：`stadium/models/st_040/`、`st_041/`（体育场整体，含 `st_040_stadium_all.prefab`、`st_041_stadium_all.prefab`）、`st_Goal/`（球门 4 个 prefab）、`st_Ball/`（球场自带足球 st_ball_000~030）
- **球员 Prefab**：`player_prefabs/sample_player_team_B/model_B_*.prefab`（蓝队）与 `sample_player_team_R/model_R_*.prefab`（红队）——**两套不同颜色队伍 prefab，可直接区分 A/B**
- **动画控制器**：`Scenes/Animations_Controller/Animation_Test_Controller_*.controller`（多个现成 controller）
- **脚本**：`Scripts/FogController.cs` 等
- 结论：**动画、球场、球门、足球、两色球员 prefab 齐全**，满足评分项「足球场、角色动画素材使用」。

### 3.4 unity-mcp-beta_工具包.zip（18 MiB）
- Unity MCP 源码包（含 `.claude/`、`MCPForUnity/`、`CustomTools/`、`CLAUDE.md`、LICENSE、GitHub Actions 等）
- 用途：连接 Unity Editor 的 MCP 工具。**仅为源码包，未安装到本机 MCP 配置**。

## 4. 版权/许可

- 足球场素材 `Soccer Players Stadiums Pack`：Asset Store 资源（`licenseType: Store` 见足球 fbx.meta）。
- 足球运动员 / 足球素材：用户提供，无独立 LICENSE 文件。
- 未发现独立的许可/版权声明文件。课程作业内部使用，风险低。
