# CHANGELOG

## 相对教师原始脚本的调整（V2 最终）

教师提供 3 份脚本：`Vehicle.cs`、`Steering.cs`、`AILocomotion.cs`。本实验保留其分层结构，做以下调整与新增。

### 1. 修改的教师脚本

| 文件 | 改动 |
|---|---|
| Vehicle.cs | ① Start/Update 改为 `virtual`（派生类可扩展）；② 参数加 `Min`/`Range` 校验；③ 力合成对每个 Steering 做 `null`/`enabled`/`activeInHierarchy` 三重检查（防空引用）；④ 新增 `ResetMotion()` 供复位复用 |
| Steering.cs | 基本沿用教师版，`weight` 加 `Min(0)` 校验 |
| AILocomotion.cs | ① 修正动画空引用：`Animator` 为可选组件，仅在参数存在且类型匹配时 `SetBool`/`SetFloat`（教师版直接 `m_animator.SetBool` 会在无 Animator 时空引用）；② 用 `velocity.magnitude > 0.15f` 代替教师版 `velocity == Vector3.zero`（浮点直接判等不可靠）；③ 支持 `ResetMotion` |

### 2. 新增脚本（教师脚本之外）

| 文件 | 职责 |
|---|---|
| BallVehicle.cs | 继承 Vehicle，把足球 Rigidbody 的真实速度同步到 `Vehicle.velocity`，供 Pursuit 读取球速（教师版 Pursuit 要求 target 有 Vehicle，足球是 Rigidbody 没有 Vehicle，此脚本桥接） |
| SteeringForPursuit.cs | 预测追逐：`T = distance/(pursuerMaxSpeed+targetSpeed)`，`futurePosition = pos + vel*T`，平面化忽略 y，含 `maxPredictionTime` 保护。**注：教师参考代码的 head-on 点积分支（迎面直接追当前位）在追球场景意义不大，已简化，未实现** |
| FootTriggerShoot.cs | 脚部 Trigger + Space 键 + Animation Event 三种踢球入口，`hasKicked` 防重复踢球，`ResetKickState` 复位 |
| SoccerReceiveController.cs | 接球半径检测、停球（线速/角速归零）、关闭 Pursuit、吸附持球点、`ResetReceive` 复位 |
| SoccerExperimentManager.cs | R 键全场景复位 + HUD 状态提示 |
| SoccerDemoReadmeMarker.cs | 场景标记组件 |

### 3. 编辑器工具（本次执行新增）

| 文件 | 职责 |
|---|---|
| SoccerExperimentSceneBuilder.cs | 一键生成基础场景（菜单 + `-executeMethod` 自动化入口），保存到 `Assets/Scenes/SoccerExperiment.unity` 并加入 Build Settings |
| SoccerSceneEnhancer.cs | **本次新增**：用真实素材（球员 prefab、足球 FBX、球门 prefab）替换基础几何体，自动创建 Animator Controller（isRun/Speed/Kick/Receive 参数，绑定 stand/run/instep/ballstop 动画），关闭 applyRootMotion |
| TuneScene.cs | **本次新增**：微调 B 位置/速度/接球半径、球 Drag，稳定接球演示 |
| AssetProbe.cs / SceneVerifier.cs / MissingScriptChecker.cs / RuntimeSmokeTest.cs | **本次新增**：素材探查、场景结构验证、Missing Script 检测、运行时冒烟自测（均供 batchmode 自动化验收用） |

### 4. 工程配置修复（本次执行）

| 问题 | 修复 |
|---|---|
| manifest.json 缺 `com.unity.modules.imgui` → `GUI` 编译错误 | 补 imgui 模块 |
| manifest.json 缺 `com.unity.ugui` → 素材包 Mask.cs 编译错误 | 补 ugui 包 |

### 5. 与教师参考代码的已知差异（诚实说明）

1. **Pursuit 的 head-on 点积分支**：教师版 `SteeringForPursuit` 有「目标迎面而来时直接追当前位」的分支（`Vector3.Dot(transform.forward, target.forward) < -0.95`）。本项目版简化掉了该分支，统一走预测。对「B 追滚动的足球」场景，预测公式已足够；若严格对齐教师代码可补回该分支。
2. **踢球触发**：教师指导书用脚部 Trigger 碰撞检测，本项目增加 Space 键 + Animation Event 入口作为更稳定的演示方式（Trigger 碰撞对快速滚动的球可能漏检）。
3. **停球**：指导书将停球列为「可选」，本项目作为增强目标实现（接球半径 + 速度归零 + 吸附）。
