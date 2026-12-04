using UnityEngine;

/// <summary>预测追逐：T=距离/(追逐者最大速度+目标速度)，追向目标预测位置。</summary>
[RequireComponent(typeof(Vehicle))]
public class SteeringForPursuit : Steering
{
    public GameObject target;
    public bool isPlanar = true;
    [Min(0f)] public float maxPredictionTime = 2.5f;
    private Vehicle selfVehicle;
    private Vehicle targetVehicle;

    private void Awake() { selfVehicle = GetComponent<Vehicle>(); CacheTarget(); }
    private void CacheTarget() { targetVehicle = target != null ? target.GetComponent<Vehicle>() : null; }

    public override Vector3 Force()
    {
        if (selfVehicle == null) selfVehicle = GetComponent<Vehicle>();
        if (target == null) return Vector3.zero;
        if (targetVehicle == null || targetVehicle.gameObject != target) CacheTarget();
        if (targetVehicle == null) return Vector3.zero;

        Vector3 toTarget = target.transform.position - transform.position;
        Vector3 targetVelocity = targetVehicle.velocity;
        Vector3 selfVelocity = selfVehicle.velocity;
        if (isPlanar) { toTarget.y = 0f; targetVelocity.y = 0f; selfVelocity.y = 0f; }

        float closingSpeed = Mathf.Max(0.01f, selfVehicle.maxSpeed + targetVelocity.magnitude);
        float predictionTime = Mathf.Clamp(toTarget.magnitude / closingSpeed, 0f, maxPredictionTime);
        Vector3 futurePosition = target.transform.position + targetVelocity * predictionTime;
        if (isPlanar) futurePosition.y = transform.position.y;
        Vector3 desiredVelocity = (futurePosition - transform.position).normalized * selfVehicle.maxSpeed;
        if (isPlanar) desiredVelocity.y = 0f;
        return desiredVelocity - selfVelocity;
    }

    public void SetTarget(GameObject newTarget) { target = newTarget; CacheTarget(); }
}
