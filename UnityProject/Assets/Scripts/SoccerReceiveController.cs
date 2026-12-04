using UnityEngine;

/// <summary>球员 B 接球：进入半径后停球、停止追逐并可将球附着到持球点；R 复位由 Manager 处理。</summary>
[RequireComponent(typeof(AILocomotion))]
public class SoccerReceiveController : MonoBehaviour
{
    public GameObject ball;
    public Transform holdPoint;
    [Min(0.2f)] public float catchRadius = 1.0f;
    public bool attachBallAfterCatch = true;
    public string receiveTriggerName = "Receive";
    private AILocomotion locomotion;
    private SteeringForPursuit pursuit;
    private Animator animator;
    private bool caught;

    public bool HasCaught { get { return caught; } }
    private void Awake()
    {
        locomotion = GetComponent<AILocomotion>();
        pursuit = GetComponent<SteeringForPursuit>();
        animator = GetComponentInChildren<Animator>();
    }
    private void Update()
    {
        if (caught || ball == null) return;
        Vector3 delta = ball.transform.position - transform.position; delta.y = 0f;
        if (delta.sqrMagnitude > catchRadius * catchRadius) return;
        CatchBall();
    }
    private void CatchBall()
    {
        caught = true;
        if (pursuit != null) pursuit.enabled = false;
        Rigidbody rb = ball.GetComponent<Rigidbody>();
        if (rb != null) { rb.velocity = Vector3.zero; rb.angularVelocity = Vector3.zero; rb.isKinematic = attachBallAfterCatch; }
        BallVehicle bv = ball.GetComponent<BallVehicle>(); if (bv != null) bv.SyncVelocity();
        if (attachBallAfterCatch && holdPoint != null)
        {
            ball.transform.SetParent(holdPoint, false);
            ball.transform.localPosition = Vector3.zero;
            ball.transform.localRotation = Quaternion.identity;
        }
        if (animator != null)
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.name == receiveTriggerName && p.type == AnimatorControllerParameterType.Trigger) { animator.SetTrigger(receiveTriggerName); break; }
        locomotion.ResetMotion();
        locomotion.enabled = false;
    }
    public void ResetReceive()
    {
        caught = false;
        if (pursuit != null) pursuit.enabled = true;
        if (locomotion != null) { locomotion.enabled = true; locomotion.ResetMotion(); }
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null)
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.name == receiveTriggerName && p.type == AnimatorControllerParameterType.Trigger) animator.ResetTrigger(receiveTriggerName);
    }
}
