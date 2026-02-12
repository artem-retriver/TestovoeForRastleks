using Unity.Entities;
using Unity.Mathematics;

public struct Knockback : IComponentData
{
    public float3 Value; 
    public float3 Velocity;
}

public struct HitFlash : IComponentData
{
    public float Timer;
}