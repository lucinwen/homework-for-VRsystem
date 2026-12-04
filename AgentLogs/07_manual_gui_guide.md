# 手动 GUI 补录指南（完成截图 / 录屏 / 动画确认）

本工程的代码、编译、场景生成、素材导入、运行时闭环均已由 Agent 通过 batchmode 自动化验证通过。
以下 **8 项截图 + 1 条视频 + 动画视觉确认** 需要你在 Unity Editor GUI 中完成（batchmode 无法截图/录屏）。

## 前置：打开工程

1. Unity Hub → 添加项目 → 选择 `D:\Unity\Projects\SoccerExperiment` → 用 **2022.3.62f3c1** 打开。
2. 等待编译 + 素材导入完成（Console 应无红色 Error）。
3. 打开场景 `Assets/Scenes/SoccerExperiment.unity`。

## 一、Inspector 截图（Play 前，静态）

| 文件名 | 截图内容 |
|---|---|
| `Evidence/Final/01_scene_overview.png` | Scene 视图整体（或 Game 视图），能看到球场、A、B、足球、球门 |
| `Evidence/Final/02_playerA_foot_trigger.png` | 选中 Player_A_Kicker → FootCollider，截图 Inspector（SphereCollider IsTrigger=true + FootTriggerShoot 参数） |
| `Evidence/Final/03_ball_rigidbody.png` | 选中 SoccerBall，截图 Inspector（Tag=Ball、SphereCollider、Rigidbody Mass=0.45 Drag=0.5、BallVehicle） |
| `Evidence/Final/04_playerB_pursuit.png` | 选中 Player_B_Receiver，截图 Inspector（AILocomotion、SteeringForPursuit target=SoccerBall、SoccerReceiveController ball/holdPoint/catchRadius） |

## 二、运行截图（Play 后，动态）

1. 点击 Play。
2. 按 **Space** → 立即截 Game 视图 → `05_kick_frame.png`（踢球瞬间，球刚获得速度）。
3. 等待 2–3 秒，球员 B 追逐球 → 截图 → `06_pursuit_frame.png`（B 追球中）。
4. B 追上球停球 → 截图 → `07_receive_frame.png`（球停、B 停）。
5. 按 **R** → 截图 → `08_reset_frame.png`（球回起点、B 回起点）。

## 三、录屏（20–40 秒连续视频）

推荐用 Unity Recorder（Package Manager 安装）或屏幕录制软件（OBS / Windows 自带 Xbox Game Bar `Win+G`）：

1. Play 后开始录。
2. 完整录一段：开场 → Space 踢球 → B 追球 → 停球 → R 复位 → 再 Space 踢球 → 再停球（至少 3 轮，证明可重复）。
3. 保存为 `Evidence/Final/soccer_pass_pursuit_receive.mp4`。

## 四、动画状态确认（T07）

Play 后打开 Animator 窗口（Window → Animation → Animator），分别选中 Player_A_Kicker 和 Player_B_Receiver：

- **A**：静止时在 Idle（3D_tachi），按 Space 后短暂进入 Kick（3D_instep_r）。
- **B**：追球时从 Idle 切到 Run（3D_run，loop），接球时切到 Receive（3D_ballstop）。

若状态切换正常，T07 记为 PASS；若某动画未播放，记录到 TEST_REPORT 缺陷表。

## 五、不同球速测试（T08b/c）

1. Play 前选中 Player_A_Kicker → FootCollider → FootTriggerShoot，把 **Kick Speed** 改为 **18**。
2. Play，按 Space，观察 B 能否接球。记录结果（能/不能 + 原因）。
3. 再改 **22** 重复。
4. 若接不到，按 TEST_REPORT 要求调整 B 起点/速度/接球半径后重测并记录。

## 六、回填报告

完成截图/录屏后，把真实结果回填到 `TEST_REPORT.md`（T02/T07/T08b/T08c/T09 从 BLOCKED/NOT VERIFIED 改为 PASS/FAIL），并把截图插入报告对应章节（图 2–图 8 + 视频）。

## 截图保存位置

```
D:\Unity\Projects\SoccerExperiment\..\..\足球传接球AI操控行为实验成果包_V2\Evidence\Final\
```

（也可直接存到成果包的 `Evidence/Final/` 目录）
