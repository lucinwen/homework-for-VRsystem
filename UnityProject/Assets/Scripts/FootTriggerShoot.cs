using UnityEngine;

/// <summary>球员 A 脚部触发器。Space 触发演示；Animation Event 可调用 KickBallInRange。</summary>
[RequireComponent(typeof(SphereCollider))]
public class FootTriggerShoot : MonoBehaviour
{
    public string ballTag = "Ball";
    [Min(1f)] public float kickSpeed = 15f;
    [Range(0f, 0.25f)] public float liftFactor = 0.025f;
    [Min(0.1f)] public float kickRange = 1.35f;
    public KeyCode kickKey = KeyCode.Space;
    public bool allowKeyboardInput = true;
    public bool autoKickOnContact;
    public string kickTriggerName = "Kick";
    private bool hasKicked;
    private Animator animator;
    private Transform playerRoot;
    private Vector3 initialBallPosition;

    private void Awake()
    {
        GetComponent<SphereCollider>().isTrigger = true;
        playerRoot = transform.root;
        animator = playerRoot.GetComponentInChildren<Animator>();
    }
    private void Update()
    {
        if (allowKeyboardInput && Input.GetKeyDown(kickKey))
        {
            if (animator != null && HasParameter(animator, kickTriggerName, AnimatorControllerParameterType.Trigger))
                animator.SetTrigger(kickTriggerName);
            KickBallInRange();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (autoKickOnContact && other.CompareTag(ballTag)) Kick(other.attachedRigidbody);
    }
    public bool KickBallInRange()
    {
        if (hasKicked) return false;
        Collider[] hits = Physics.OverlapSphere(transform.position, kickRange);
        foreach (Collider hit in hits)
        {
            if (hit != null && hit.CompareTag(ballTag))
            {
                Rigidbody rb = hit.attachedRigidbody != null ? hit.attachedRigidbody : hit.GetComponent<Rigidbody>();
                if (Kick(rb)) return true;
            }
        }
        return false;
    }
    private bool Kick(Rigidbody rb)
    {
        if (hasKicked || rb == null) return false;
        hasKicked = true;
        rb.isKinematic = false;
        rb.transform.SetParent(null, true);
        Vector3 direction = playerRoot.forward; direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) direction = Vector3.forward;
        direction.Normalize();
        rb.velocity = direction * kickSpeed + Vector3.up * (kickSpeed * liftFactor);
        rb.angularVelocity = Vector3.Cross(Vector3.up, direction) * 7f;
        BallVehicle bv = rb.GetComponent<BallVehicle>(); if (bv != null) bv.SyncVelocity();
        return true;
    }
    public void ResetKickState() { hasKicked = false; }
    private static bool HasParameter(Animator a, string name, AnimatorControllerParameterType type)
    {
        foreach (AnimatorControllerParameter p in a.parameters) if (p.name == name && p.type == type) return true;
        return false;
    }
    private void OnDrawGizmosSelected() { Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, kickRange); }
}
