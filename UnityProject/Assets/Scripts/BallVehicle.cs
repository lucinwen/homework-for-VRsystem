using UnityEngine;

/// <summary>将 Rigidbody 的真实速度同步到 Vehicle.velocity，供 Pursuit 预测使用。</summary>
[RequireComponent(typeof(Rigidbody))]
public class BallVehicle : Vehicle
{
    private Rigidbody body;
    protected override void Start()
    {
        body = GetComponent<Rigidbody>();
        base.Start();
        SyncVelocity();
    }
    private void FixedUpdate() { SyncVelocity(); }
    public void SyncVelocity()
    {
        if (body == null) body = GetComponent<Rigidbody>();
        if (body == null) return;
        velocity = body.velocity;
    }
    public override void ResetMotion()
    {
        base.ResetMotion();
        if (body == null) body = GetComponent<Rigidbody>();
        if (body != null) { body.velocity = Vector3.zero; body.angularVelocity = Vector3.zero; }
        velocity = Vector3.zero;
    }
}
