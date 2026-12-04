using UnityEngine;

/// <summary>演示流程状态与 R 键复位。所有状态均可从 Inspector 绑定。</summary>
public class SoccerExperimentManager : MonoBehaviour
{
    public Transform playerA;
    public Transform playerB;
    public Transform ball;
    public FootTriggerShoot kicker;
    public SoccerReceiveController receiver;
    public KeyCode resetKey = KeyCode.R;
    private Vector3 aStartPos, bStartPos, ballStartPos;
    private Quaternion aStartRot, bStartRot;
    private Rigidbody ballBody;
    private BallVehicle ballVehicle;
    private string status = "准备就绪：按 Space 踢球，按 R 复位";

    private void Start()
    {
        if (playerA != null) { aStartPos = playerA.position; aStartRot = playerA.rotation; }
        if (playerB != null) { bStartPos = playerB.position; bStartRot = playerB.rotation; }
        if (ball != null) { ballStartPos = ball.position; ballBody = ball.GetComponent<Rigidbody>(); ballVehicle = ball.GetComponent<BallVehicle>(); }
    }
    private void Update()
    {
        if (Input.GetKeyDown(resetKey)) ResetExperiment();
        if (receiver != null && receiver.HasCaught) status = "接球完成：足球已停稳。按 R 可再次演示。";
        else if (kicker != null && ballBody != null && ballBody.velocity.sqrMagnitude > 0.1f) status = "传球进行中：球员 B 正在预测追球……";
    }
    public void ResetExperiment()
    {
        if (ball != null)
        {
            ball.SetParent(null, true);
            if (ballBody == null) ballBody = ball.GetComponent<Rigidbody>();
            if (ballBody != null) { ballBody.isKinematic = false; ballBody.velocity = Vector3.zero; ballBody.angularVelocity = Vector3.zero; }
            ball.position = ballStartPos;
            if (ballVehicle == null) ballVehicle = ball.GetComponent<BallVehicle>();
            if (ballVehicle != null) ballVehicle.ResetMotion();
        }
        if (playerA != null) { playerA.position = aStartPos; playerA.rotation = aStartRot; }
        if (playerB != null) { playerB.position = bStartPos; playerB.rotation = bStartRot; }
        if (receiver != null) receiver.ResetReceive();
        if (kicker != null) kicker.ResetKickState();
        status = "已复位：按 Space 开始下一轮，按 R 可随时复位";
    }
    private void OnGUI()
    {
        GUI.Box(new Rect(18, 18, 390, 76), "足球传接球 AI 操控行为实验\n" + status + "\nSpace：踢球    R：复位");
    }
}
