using UnityEngine;

/// <summary>所有个体操控行为的基类。</summary>
public abstract class Steering : MonoBehaviour
{
    [Min(0f)] public float weight = 1f;

    /// <summary>返回世界坐标系下的操控力。</summary>
    public virtual Vector3 Force()
    {
        return Vector3.zero;
    }
}
