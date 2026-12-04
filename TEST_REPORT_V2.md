# V2 测试报告模板（禁止预填 PASS）

状态定义：PASS=真实执行成功且有证据；FAIL=执行失败；BLOCKED=环境/素材/权限阻断；NOT VERIFIED=尚未执行或无证据。

| ID | 验收内容 | 结果 | 证据路径 | 备注/复现步骤 |
|---|---|---|---|---|
| T01 | Unity 工程打开、脚本编译、Console 无 Error | NOT VERIFIED | | |
| T02 | 球场、球门、A/B、足球可见且构图清晰 | NOT VERIFIED | | |
| T03 | Space 触发一次踢球，方向/速度合理 | NOT VERIFIED | | |
| T04 | Pursuit 读取足球真实速度并预测未来位置 | NOT VERIFIED | | |
| T05 | B 接球后球线速度与角速度归零 | NOT VERIFIED | | |
| T06 | R 复位后连续完成 3 次演示 | NOT VERIFIED | | |
| T07 | Animator Avatar、参数、动作状态均正常 | NOT VERIFIED | | |
| T08a | Kick Speed=15 m/s | NOT VERIFIED | | |
| T08b | Kick Speed=18 m/s | NOT VERIFIED | | |
| T08c | Kick Speed=22 m/s | NOT VERIFIED | | |
| T09 | 连续 20–40 秒演示视频完整清晰 | NOT VERIFIED | | |
| T10 | 关闭并重新打开 Unity 工程可复现 | NOT VERIFIED | | |

## 缺陷与修复记录
| 日期 | 问题 | 根因 | 修复 | 回归测试 |
|---|---|---|---|---|

## 证据索引
截图、视频、Console 日志均放入 `Evidence/Final/` 与 `AgentLogs/`。
