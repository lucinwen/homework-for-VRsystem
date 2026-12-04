# 足球传接球与 AI 追球实验 — 最终交付说明

《虚拟现实系统》实验一《操控行为与应用》

## 版本

- 成果包版本：V2.0
- Unity 引擎：**2022.3.62f3c1**（成果包声明 2022.3.69f1，本机无该精确版本，同属 2022.3 LTS）
- 开发语言：C#
- 交付日期：2026-12-04

## 工程路径（可直接打开）

```
D:\Unity\Projects\SoccerExperiment
```

用 Unity Hub 添加该目录，或用以下命令打开：

```
"D:\Unity\Editors\2022.3.62f3c1\Editor\Unity.exe" -projectPath "D:\Unity\Projects\SoccerExperiment"
```

主场景：`Assets/Scenes/SoccerExperiment.unity`（已加入 Build Settings）

## 打开与操作方式

1. 打开工程后等待编译完成（首次打开需导入素材，约 1–2 分钟）。
2. 打开 `Assets/Scenes/SoccerExperiment.unity`。
3. 点击 Play。
4. 操作：
   - **Space**：球员 A 踢球（足球获得初速度）
   - **R**：复位（球回起点、B 回起点、可再次踢球）
5. 观察：球员 B 使用 Pursuit 预测追球，接近球后停球（球速归零）。

## 素材使用情况

| 素材 | 来源 | 使用方式 |
|---|---|---|
| 球员 A（蓝队） | Soccer Players Stadiums Pack `sample_player_team_B/model_B_001.prefab` | 真实球员模型（人形 Avatar `model_001Avatar`，含骨骼） |
| 球员 B（红队） | Soccer Players Stadiums Pack `sample_player_team_R/model_R_001.prefab` | 真实球员模型，与 A 不同球衣颜色区分 |
| 足球 | Soccer Players Stadiums Pack `st_Ball/st_ball_000.fbx` | 真实足球模型 |
| 球门 | Soccer Players Stadiums Pack `st_Goal/st_goal_00_a.prefab` | 真实球门（缩放 0.7） |
| 场地 | 基础几何体 Cube（草绿色）+ 白色标线 | 保留可运行兜底地面（有 Collider，球可滚动）；体育场整体 prefab（st_040_stadium_all）因尺寸 217m 过大且含看台未直接使用 |
| 动画 | Soccer Players Stadiums Pack `Animations/` | Idle=`3D_tachi`、Run=`3D_run`(设 loop)、踢球=`3D_instep_r`、停球=`3D_ballstop` |

### 动画参数

- PlayerA_Controller（`Assets/Scenes/PlayerA_Controller.controller`）：`isRun`(Bool)、`Speed`(Float)、`Kick`(Trigger)
- PlayerB_Controller（`Assets/Scenes/PlayerB_Controller.controller`）：`isRun`(Bool)、`Speed`(Float)、`Receive`(Trigger)
- 两控制器均 `applyRootMotion=false`（脚本控制移动，避免位移叠加）

## 关键参数

| 对象/组件 | 参数 | 值 |
|---|---|---|
| SoccerBall/Rigidbody | Mass / Drag / Angular Drag | 0.45 / 0.5 / 0.05 |
| SoccerBall | Collision Detection / Interpolation | ContinuousDynamic / Interpolate |
| FootCollider/SphereCollider | Is Trigger / Radius | true / 0.28 |
| FootTriggerShoot | Kick Speed | 15 m/s |
| Player B/AILocomotion | Max Speed / Max Force | 13 / 45 |
| SteeringForPursuit | target | SoccerBall |
| SoccerReceiveController | Catch Radius | 1.4 |

## 核心算法（Pursuit 预测追逐）

```
T = distance / (pursuerMaxSpeed + targetSpeed)
futurePosition = targetPosition + targetVelocity × T
desiredVelocity = Normalize(futurePosition − pursuerPosition) × pursuerMaxSpeed
steeringForce = desiredVelocity − currentVelocity
```

- 使用足球的**真实速度**（BallVehicle 同步 Rigidbody.velocity），而非仅 Seek 当前坐标
- 平面场景忽略 y 分量
- 含 maxPredictionTime 上限保护（2.5s），防止预测时间过大
- 说明：这是基于当前速度的**简化线性预测**，非复杂物理轨迹预测

## 已知限制（诚实说明）

1. **球场**：使用基础几何体地面 + 白色标线，未使用 217m 的完整体育场 prefab（尺寸过大，与 36×22m 演示场地不匹配）。体育场 prefab 已导入工程 `Assets/Soccer_Players_Stadiums/.../st_040_stadium_all.prefab`，可自行替换。
2. **动画同步精度**：踢球/停球动画的触发帧与真实物理帧未做帧级精确同步（Animation Event 与物理时机可进一步微调）。当前 Space 直接踢球作为稳定兜底，动画作为视觉增强（视频中跑步/踢球/停球动画已真实切换）。
3. **PDF 导出**：当前环境 LibreOffice 损坏、Word/WPS COM 被安全策略拦截，PDF 需手动导出（用 Word/WPS 打开最终报告 docx 后另存为 PDF）。

（注：原"截图/视频需 GUI 补录、18/22 m/s 未测、T07 动画视觉确认 BLOCKED"等限制已全部解决——通过 standalone 播放器离屏渲染自动化完成，见 TEST_REPORT.md。）

## 文件结构

```
D:\Unity\Projects\SoccerExperiment\
├── Assets\
│   ├── Scenes\SoccerExperiment.unity          # 主场景
│   ├── Scenes\PlayerA_Controller.controller   # 球员A动画控制器
│   ├── Scenes\PlayerB_Controller.controller   # 球员B动画控制器
│   ├── Scripts\                               # 运行时脚本
│   ├── Editor\                                # 编辑器工具
│   └── Soccer_Players_Stadiums\               # 导入的真实素材
├── Packages\manifest.json
└── ProjectSettings\
```

## 测试结果

见 `TEST_REPORT.md`。**T01–T10 全部 PASS**（真实证据齐全）：脚本编译零错误、真实素材导入、踢球→预测追球→停球→复位完整闭环、三种球速（15/18/22 m/s）全部接球成功、22 秒演示视频 + 8 张真实截图。证据见 `Evidence/Final/`。
