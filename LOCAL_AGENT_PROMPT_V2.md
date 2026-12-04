# V2 本地 Agent 总任务书｜Unity 足球传接球与 AI 追球实验

你是本项目的执行 Agent。目标是交付**真实可运行、可重复演示、证据完整、报告与实际一致**的课程作业。禁止只给建议、只写代码、只生成场景就宣布完成。

## 0. 最重要的真实性原则
- 原始老师指导书、报告模板、课件、追逐算法节选、教师 C# 文件是课程要求的第一依据。
- 本包中的脚本/场景生成器是工程起点，不代表已通过 Unity 验收。
- 不得伪造 Unity 截图、视频、测试数据、动画资源名称、Unity Console 结果或“通过”状态。
- 无法完成的项目明确标记 BLOCKED / NOT VERIFIED，并说明原因、日志和下一步。
- 不要在未确认用户工作区前覆盖项目；先检查当前目录、磁盘空间、Unity 安装与工程版本。

## 1. 交付目标与评分映射
课程《虚拟现实系统》实验一《操控行为与应用》。主流程：球员 A 踢出足球 → 球员 B 通过 Pursuit 预测追球 → 球员 B 接球/停球。停球为指导书可选项，但本包将其作为增强目标。
评分项：
1) 足球场、角色动画素材使用；
2) 个体追随、传球动画效果；
3) 报告撰写规范性。
必须录制连续演示视频。

## 2. 开始前必须盘点
按顺序执行并写入 `AgentLogs/00_environment_audit.md`：
1) 当前工作目录、Windows 版本、磁盘可用空间；
2) Unity Hub 与已安装 Editor 版本；优先 2022.3.69f1，若无则先报告可用版本，不要擅自改项目版本；
3) Codex/Agent 当前是否能访问 Unity Editor；
4) MCP 是否已配置、Unity Editor 是否已连接；
5) 检查 ZIP、RAR 是否完整；保留 SourceMaterials 原始压缩包；
6) 检查项目文件夹是否已有 Assets/ProjectSettings，避免把 UnityProject 子目录误当成已打开工程。

## 3. 阅读课程材料（不可跳过）
- `SourceMaterials/实验一指导书_原始文件.docx`
- `SourceMaterials/实验报告模板_原始文件.docx`
- `SourceMaterials/实验一背景材料_课件.pptx`（69 页，重点关注 Vehicle、AILocomotion、Steering、Pursuit、Arrive、物理与角色动画）
- `SourceMaterials/追随_Unity3D人工智能编程精粹节选.pdf`（追逐行为的预测位置、预测时间与点积说明）
- 三份教师脚本 `Vehicle_教师提供.cs`、`Steering_教师提供.cs`、`AILocomotion_教师提供.cs`
- 三个素材包 RAR
- `SourceMaterials/unity-mcp-beta_工具包.zip` 内 README、Unity MCP Skill、安装/连接文档

先生成 `AgentLogs/01_source_audit.md`：列出各素材包内容、角色模型格式、Rig、动画片段、足球/球场资源、版权/许可文件（若存在）。若工具无法解压 RAR，报告实际缺少的解压工具；尝试系统已安装 WinRAR/7-Zip/unrar，不要静默跳过。

## 4. 工程构建与 MCP
- 使用独立项目 `UnityProject/` 或新建干净 Unity 项目；不得把课程包直接复制覆盖用户其他项目。
- 将 `UnityProject/Assets` 导入实际 Unity 项目，确认 Unity Editor 打开的是正确工程。
- MCP ZIP 只是工具源包，不代表 MCP 已安装。阅读其 README/Skill，核对仓库版本和官方安装流程；检查现有配置后再改。不要把 `.claude` 文件夹直接覆盖到用户全局目录。
- 如果 MCP 可用：先读 Editor 状态、Hierarchy、Console；每轮修改后等待编译并读取 Console；使用真实 Editor/Game 截图。
- 如果 MCP 不可用：继续使用本地 Unity Editor/文件操作可完成的工作；只有确实需要 GUI 且无法访问时才请求用户介入。不可把“工具未连接”当成停止全部工作的理由。
- 新建场景后保存为 `Assets/Scenes/SoccerExperiment.unity`，并在 Build Settings 中加入该场景。

## 5. 素材导入优先级
1) 真实足球场模型/贴图；
2) 两名可区分的真实球员模型；
3) 可用的 Idle / Run / Kick / Receive 或同义动画；
4) 足球模型。
对每个 FBX 检查 Rig 类型、Avatar、Animation Type、Root Transform、Loop Time、材质贴图引用。不同 Avatar 的动作不能直接假定兼容。若只有一个球员模型，可复制实例并用不同球衣材质区分；不得声称两套不同模型。
若某类资源无法用，保留可运行兜底几何体，但必须在报告写清楚兜底内容，并继续尝试导入可用真实素材。

## 6. 场景结构与组件契约
场景至少包含：`SoccerPitch`、`Player_A_Kicker`、`Player_B_Receiver`、`SoccerBall`、两个球门、`Main Camera`、`Directional Light`、`SoccerExperimentManager`。

### 球员 A
- 根节点保留 Animator（若有）、CharacterController、AILocomotion。
- `FootCollider` 必须是子物体，SphereCollider 的 Is Trigger=true；挂 `FootTriggerShoot`。
- FootCollider 的位置必须按模型骨骼/脚部实际位置校准，不能只按默认 Capsule 偏移。
- Space 可触发 Kick；若 Kick 动画可用，检查 Animator Trigger 参数，并尽可能将动画事件与真实踢球帧同步。若动画事件不可用，Space 直接踢球作为稳定兜底。

### 足球
- Tag 为 `Ball`；SphereCollider + Rigidbody + BallVehicle。
- Rigidbody 参考：Mass 0.4–0.5 kg、Drag 0.3–0.5、Angular Drag 0.05；连续碰撞检测；Interpolation 开启。
- 场地标线/装饰不得带会干扰球滚动的 Collider；地面必须有 Collider。

### 球员 B
- CharacterController + AILocomotion + SteeringForPursuit + SoccerReceiveController。
- Pursuit.target 必须指向 SoccerBall。
- SoccerReceiveController.ball / holdPoint 必须正确绑定。
- 接球时：追逐关闭、球速/角速度清零、角色停下、Receive 动画（若存在）触发。

### 追逐算法
- 必须使用足球的真实速度，而不是仅仅 Seek 当前坐标。
- 预测关系：`T = distance / (pursuerMaxSpeed + targetSpeed)`；`futurePosition = targetPosition + targetVelocity * T`；`desiredVelocity` 指向 futurePosition；`steeringForce = desiredVelocity - currentVelocity`。
- 平面足球场景应将 y 分量排除在距离、速度和预测中。
- 防止分母为 0、目标丢失、空引用、预测时间过大等异常。
- 说明这是基于当前速度的简化线性预测，不要夸大为复杂物理轨迹预测。

## 7. 必须实现的演示操作
- Play 后 HUD 显示操作提示；Space：踢球；R：复位。
- 第一次按 Space：A 的踢球逻辑触发，足球获得初速度。
- B 开始预测追逐；用 Inspector/Debug 绘制或日志证明 target velocity 与 futurePosition 有效。
- B 接近球后完成接球/停球，球体停止，B 停止跑动。
- 按 R 后，球回到初始位置、取消父子关系、恢复 Rigidbody 动力学、B 回到起点并恢复 Pursuit、A 允许再次踢球。
- 连续完成至少 3 次完整循环。

## 8. 动画工作流（重点）
- 先盘点素材动画，再决定 Animator Controller 参数，不允许脚本写死一套参数却不检查 Controller。
- 推荐参数：`Speed` Float、`isRun` Bool、`Kick` Trigger、`Receive` Trigger；实际命名可调整，但要同步更新脚本并记录。
- A 至少有 Idle/踢球；B 至少有 Idle/Run/接球。若只有 Run/Idle 可用，仍要完成核心演示，并明确踢球/接球动作缺失，继续寻找可用替代动画。
- 检查 Root Motion 是否导致脚本移动与动画位移叠加；若脚本控制运动，通常关闭 Apply Root Motion。
- 不允许只因为 Animator 不报错就认定动画完成；必须在 Play 中观察状态切换。

## 9. 真实验收矩阵（所有项必须实际执行）
测试结果只能填写 PASS / FAIL / BLOCKED / NOT VERIFIED，并附证据文件路径。
- T01：场景打开，无 Missing Script；Console 无 Error。
- T02：场地、两名角色、足球、球门可见，Game 镜头构图可读。
- T03：Space 只触发一次踢球；球速方向合理；不重复施力。
- T04：B 的 Pursuit 使用目标速度预测，不是 Seek；至少记录一帧位置/速度/预测点。
- T05：B 接近足球后成功停球，足球线速度和角速度归零。
- T06：按 R 复位成功；完整流程连续做 3 次。
- T07：动画状态与实际动作对应；无 Missing Animator Parameter / Avatar 警告。
- T08：分别测试 Kick Speed 15、18、22 m/s，记录是否能接球及原因；若某速度下接不到，不得隐藏失败，调整 B 起点/速度/接球半径后重测并记录。
- T09：至少录制一条 20–40 秒无剪辑连续视频，清晰包含踢球、追球、停球、复位。
- T10：关闭 Unity 后重新打开项目与场景，确认工程可复现。

每个 PASS 需要真实证据：截图/视频/Console 日志/Inspector 参数。不得以代码存在代替功能通过。

## 10. 必须生成的证据文件
`Evidence/Final/`：
- `01_scene_overview.png`
- `02_playerA_foot_trigger.png`
- `03_ball_rigidbody.png`
- `04_playerB_pursuit.png`
- `05_kick_frame.png`
- `06_pursuit_frame.png`
- `07_receive_frame.png`
- `08_reset_frame.png`
- `soccer_pass_pursuit_receive.mp4`
另生成 `AgentLogs/` 内环境审计、素材审计、编译日志、测试记录。

## 11. 报告收尾
以 `Docs/Final/实验一_操控行为与应用_实验报告完善稿.docx` 为基础：
- 保留原哈工大报告封面与模板字段；姓名/学号按原模板和用户已提供资料填写；实验室名称未知则留空，不编造。
- 将真实截图放入对应章节并配图注；写明实际 Unity 版本、模型/动画来源、关键参数、算法流程、测试过程、实验心得。
- 将所有“待实测”替换为真实测试结论；失败项如实说明，不得伪造通过。
- 删除红色模板说明，保留教师评语和签字栏空白。
- 导出 PDF，检查页码、分页、字体、表格、图片清晰度；确保 DOCX/PDF 内容一致。

## 12. 最终交付清单
- `Docs/Final/实验一_操控行为与应用_最终报告.docx`
- `Docs/Final/实验一_操控行为与应用_最终报告.pdf`
- 完整 Unity 工程（至少包含 Assets、Packages、ProjectSettings；不要只交 Scripts）
- `Evidence/Final/` 全部真实截图和视频
- `README_FINAL.md`：版本、打开方式、操作方式、素材使用情况、已知限制
- `TEST_REPORT.md`：逐项结果、证据路径、复现步骤
- `CHANGELOG.md`：相对教师脚本的改动
- `AgentLogs/`：环境审计、素材审计、关键编译/运行日志

## 13. 工作节奏
每阶段先执行、再验证、再记录。先完成最小可运行闭环，再提升视觉和动画，不要先花大量时间装饰场景。遇到错误先读取 Console 和堆栈定位，不要盲目重写。阶段结束时简短报告真实进展，但继续执行，不要把阶段报告当最终交付。

## 14. 最终汇报格式
- 已完成：列具体文件和可观察结果。
- 测试：PASS/FAIL/BLOCKED/NOT VERIFIED，附证据。
- 未完成：说明原因与最短补救步骤。
- 工程路径：给出可打开的 Unity 工程目录。
- 报告与视频：给出准确文件路径。
只有所有必要验收项完成，才可以说“最终完成”。
