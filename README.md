# 足球传接球与 AI 追球实验｜成果包

## 目标
完成《虚拟现实系统》实验一“操控行为与应用”：球员 A 踢球，球员 B 使用 Pursuit 预测追球，并尽可能完成接球停球；提交规范实验报告、Unity 场景、脚本、真实运行截图与演示视频。

## 文件结构
- `UnityProject/Assets/Scripts/`：可直接导入 Unity 的 C# 脚本。
- `UnityProject/Assets/Editor/SoccerExperimentSceneBuilder.cs`：一键生成基础足球演示场景。
- `Docs/实验一_操控行为与应用_实验报告完善稿.docx`：按课程模板扩写的报告稿。
- `Docs/系统流程图.png`：实验系统流程图。
- `SourceMaterials/`：用户提供的原始指导书、模板、PPT、PDF、脚本、RAR 素材与 Unity MCP 工具包。
- `Evidence/`：本地 Unity 运行后保存真实截图与视频的位置。
- `LOCAL_AGENT_PROMPT.md`：交给本地 Codex/Agent 的完整执行指令。

## Unity 运行步骤
1. 使用 Unity 2022.3.69f1（用户群聊截图中提供的版本）。
2. 新建 3D 项目，或在用户现有项目中操作；不要覆盖无关工程。
3. 将 `UnityProject/Assets` 合并复制到 Unity 项目的 `Assets`。
4. 等待 Unity 编译完成，打开菜单 `Tools → Soccer Experiment → Build Demo Scene`。
5. 生成 `Assets/SoccerExperiment.unity` 后按 Play。默认按 `Space` 踢球；球员 B 应预测追球并在接球半径内停球。
6. 将 RAR 素材先在 Windows 本机解压，再导入真实球员、足球、球场模型及动画。替换基础 Capsule/球场几何体时，保留根节点脚本和引用。
7. 实际运行无错误后，录制从踢球到追球、停球的连续视频，并按报告附录清单截图。

## 重要真实性说明
当前交付包含脚本、场景生成器、报告稿和素材源文件，但本次生成环境没有运行用户本机 Unity Editor，也没有实际录制游戏画面。因此不把预期效果伪装成已测试结果。请由本地 Agent 在 Unity 中真实执行、检查 Console、截图和录屏，并把实际结果回填到报告。
