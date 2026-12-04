# 足球传接球 AI 操控行为实验｜V2 完整执行包

## V2 目标
在 V1 基础上补强：重复演示复位、角色动画参数防错、追逐预测平面化、场地标线碰撞干扰、完整 Agent 验收流程。

## 开始方式
1. 解压整个 V2 ZIP 到本地工作目录。
2. 先让 Codex 阅读 `LOCAL_AGENT_PROMPT_V2.md`，并严格按阶段执行。
3. 不要直接覆盖现有 Unity 工程；先完成环境盘点。
4. 用 Unity 2022.3.69f1（如果本机没有，先核实可用版本）。
5. 将 `UnityProject/Assets` 合并到实际 Unity 工程 Assets，等待编译。
6. 运行 `Tools > Soccer Experiment > Build Demo Scene`。
7. Play：Space 踢球；R 复位重演。
8. 完成真实素材替换、动画配置、Console 检查、3 次重复测试、录屏和报告回填。

## 文件说明
- `LOCAL_AGENT_PROMPT_V2.md`：唯一权威 Agent 执行指令。
- `UnityProject/Assets/Scripts`：V2 核心脚本。
- `UnityProject/Assets/Editor`：场景生成器。
- `SourceMaterials`：老师原始资料、原始脚本、RAR、MCP 工具包。
- `Docs/Final`：报告初稿；必须在真实测试后更新。
- `Evidence/Final`：真实截图与视频输出位置。

## 当前验证边界
本包在生成环境中完成了文件级构建与脚本逻辑审查，但未在用户本机 Unity Editor 中编译、运行或录屏。`TEST_REPORT.md` 初始状态保持 NOT VERIFIED。任何实际运行结果均由本地 Agent 实测后填写。
