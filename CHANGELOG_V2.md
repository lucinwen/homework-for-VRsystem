# V2 变更记录

## 相对 V1 的工程改进
1. Vehicle 的 Start/Update 生命周期改为 virtual，派生类可安全扩展；操控力合成继续保留 Steering 权重与 maxForce 限幅。
2. AILocomotion 动画组件与参数均按实际 Animator 参数类型检查；支持 ResetMotion。
3. BallVehicle 显式同步 Rigidbody 速度，并提供 ResetMotion。
4. SteeringForPursuit 在平面模式下对目标速度、距离与预测点统一忽略 y 分量，并增加最大预测时间保护。
5. FootTriggerShoot 增加踢球状态复位、避免同一轮重复踢球；键盘触发与 Animation Event 入口均保留。
6. SoccerReceiveController 增加 HasCaught 状态、停球和 ResetReceive；复位时恢复追逐和角色运动。
7. 新增 SoccerExperimentManager，提供 R 键全场景复位与 HUD 状态提示。
8. 场景生成器移除标线 Cube Collider，避免干扰足球物理；添加 Manager 引用。
9. Agent 指令升级为分阶段执行、素材审计、MCP 核验、真实证据和 T01–T10 验收矩阵。

## 重要限制
以上是代码层面的修订说明，不代表在目标 Unity 版本实际编译/运行通过。请以 `TEST_REPORT_V2.md` 中本机真实测试结果为准。
