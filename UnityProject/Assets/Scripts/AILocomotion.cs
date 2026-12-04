using UnityEngine;

/// <summary>Vehicle 的运动执行层。Animator 可选，缺少动画控制器时仍可运行。</summary>
public class AILocomotion : Vehicle
{
    private CharacterController controller;
    private Animator animator;
    public string runBoolName = "isRun";
    public string speedFloatName = "Speed";
    public float animationSpeedScale = 1f;

    protected override void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        base.Start();
    }

    private void FixedUpdate()
    {
        velocity += acceleration * Time.fixedDeltaTime;
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);
        if (isPlanar) velocity.y = 0f;

        Vector3 displacement = velocity * Time.fixedDeltaTime;
        if (controller != null)
        {
            Vector3 planarVelocity = isPlanar ? new Vector3(velocity.x, 0f, velocity.z) : velocity;
            controller.SimpleMove(planarVelocity);
        }
        else transform.position += displacement;

        Vector3 facing = isPlanar ? new Vector3(velocity.x, 0f, velocity.z) : velocity;
        if (facing.sqrMagnitude > 0.0001f)
        {
            Quaternion target = Quaternion.LookRotation(facing.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target,
                Mathf.Clamp01(damping * Time.fixedDeltaTime * 10f));
        }
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;
        float speed = velocity.magnitude;
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.name == runBoolName && p.type == AnimatorControllerParameterType.Bool)
                animator.SetBool(runBoolName, speed > 0.15f);
            else if (p.name == speedFloatName && p.type == AnimatorControllerParameterType.Float)
                animator.SetFloat(speedFloatName, speed * animationSpeedScale);
        }
    }

    public override void ResetMotion()
    {
        base.ResetMotion();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.name == runBoolName && p.type == AnimatorControllerParameterType.Bool) animator.SetBool(runBoolName, false);
                if (p.name == speedFloatName && p.type == AnimatorControllerParameterType.Float) animator.SetFloat(speedFloatName, 0f);
            }
        }
    }
}
