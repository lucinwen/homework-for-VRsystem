# 02 现有工程完成度三分账评估

评估时间：2026-12-04
评估对象：成果包 `UnityProject/`（前任 Agent 产出）

## 结论摘要

现有脚本是**代码层面完整、逻辑自洽的「可编译骨架」**，但**从未在本机 Unity Editor 中实际编译、运行、验收**。属于「已写好代码、未验证功能」的半成品状态。不是"假的"（代码是真实可读的、逻辑正确的），但也绝不是"已完成"（零运行证据、零截图、零视频）。

## 三分账

### ✅ 已完成（代码层面，逻辑经人工审查正确）

1. **三层操控结构**：Vehicle（力合成+限幅）→ Steering（抽象基类）→ AILocomotion（积分+位移+朝向+动画），与教师脚本和课件一致。
2. **BallVehicle**：把 Rigidbody 真实速度同步到 Vehicle.velocity，正确解决"Pursuit 需要读目标速度"的依赖。
3. **SteeringForPursuit**：实现预测追逐核心公式 `T = distance/(maxSpeed+targetSpeed)`、`futurePosition = pos + vel*T`，平面化忽略 y，有 maxPredictionTime 保护。
4. **FootTriggerShoot**：Space 触发 + 脚部 Trigger + Animation Event 入口，防重复踢球，物理参数合理。
5. **SoccerReceiveController**：接球半径检测、停球（线速度/角速度归零）、关闭 Pursuit、吸附持球点。
6. **SoccerExperimentManager**：R 键全场景复位 + HUD 状态提示。
7. **SoccerExperimentSceneBuilder**：一键生成基础几何体场景（草地/标线/球门/球员/球/相机/灯光），标线 Collider 已移除避免干扰球。

### ⚠️ 半成品（缺运行验证、缺素材替换、缺动画配置）

1. **从未编译/运行**：无 Library、无 .unity 场景文件、无 Console 日志、无截图视频。代码正确性只经过静态审查，未经编译器验证。
2. **素材未替换**：场景生成器只生成 Capsule 球员 + Cube 球场 + Sphere 球，**真实 FBX 素材、动画、Animator Controller 全部未接入**。评分项"足球场、角色动画素材使用"目前为 0 分状态。
3. **动画未配置**：脚本里写死了参数名 `isRun`/`Speed`/`Kick`/`Receive`，但**没有实际 Animator Controller**，`clipAnimations: []` 且无 Avatar 的球员 FBX 需要配合 unitypackage 里的动画 + PlayerBaseModel Avatar 才能动起来。
4. **Pursuit 点积分支缺失**：教师版 SteeringForPursuit 有 head-on（迎面）点积判断分支，项目版简化掉了（对追球场景影响不大，但与教师参考代码有差异，需在 CHANGELOG 说明）。
5. **球门无 Collider**：SceneBuilder 的球门是 Cube 拼接，未处理碰撞（球会穿门），对演示无碍但报告需说明。

### ❌ 假的 / 未做的

1. **无任何"已通过"的证据**：TEST_REPORT_V2.md 全部为 NOT VERIFIED，这是诚实的（前任 Agent 没有伪造）。
2. **报告稿中的截图/视频/测试结论**：全部是"待实测"占位，无真实内容。
3. **MCP 未连接**：环境审计已确认 Unity MCP 未配置。

## 下一步计划

1. 用本机 Unity 2022.3.62f3c1 实际打开工程、编译、修编译错误。
2. 用 SceneBuilder 生成基础场景，先跑通最小闭环（T01-T06 逻辑）。
3. 导入 unitypackage 的真实素材（球场/球员/足球/动画），配置 Animator，替换基础几何体。
4. 完成 T01-T10 验收 + 截图 + 视频。
5. 回填报告。
