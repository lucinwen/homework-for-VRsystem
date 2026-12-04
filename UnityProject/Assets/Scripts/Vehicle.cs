using UnityEngine;

/// <summary>操控行为运动主体：合成 Steering 力并积分得到运动加速度。</summary>
public class Vehicle : MonoBehaviour
{
    private Steering[] steerings;
    public float maxSpeed = 7f;
    public float maxForce = 25f;
    protected float sqrMaxSpeed;
    [Min(0.001f)] public float mass = 1f;
    public Vector3 velocity;
    [Range(0.01f, 1f)] public float damping = 0.9f;
    [Min(0.01f)] public float computeInterval = 0.05f;
    public bool isPlanar = true;
    protected Vector3 acceleration;
    private float timer;

    protected virtual void Start()
    {
        mass = Mathf.Max(0.001f, mass);
        maxSpeed = Mathf.Max(0.01f, maxSpeed);
        maxForce = Mathf.Max(0f, maxForce);
        sqrMaxSpeed = maxSpeed * maxSpeed;
        steerings = GetComponents<Steering>();
        timer = 0f;
    }

    protected virtual void Update()
    {
        if (steerings == null) steerings = GetComponents<Steering>();
        timer += Time.deltaTime;
        if (timer < computeInterval) return;
        Vector3 steeringForce = Vector3.zero;
        foreach (Steering steering in steerings)
        {
            if (steering != null && steering.enabled && steering.gameObject.activeInHierarchy)
                steeringForce += steering.Force() * Mathf.Max(0f, steering.weight);
        }
        steeringForce = Vector3.ClampMagnitude(steeringForce, maxForce);
        acceleration = steeringForce / Mathf.Max(0.001f, mass);
        timer = 0f;
    }

    public virtual void ResetMotion()
    {
        velocity = Vector3.zero;
        acceleration = Vector3.zero;
        timer = 0f;
    }
}
