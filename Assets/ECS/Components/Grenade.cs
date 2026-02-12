using Unity.Entities;
using Unity.Mathematics;

public struct Grenade : IComponentData
{
    public int Damage;
    public float Radius;
    public float FuseTime;
    public float Timer;
}

public struct GrenadeSpawner : IComponentData
{
    public Entity GrenadePrefab;
}

public struct GrenadeVelocity : IComponentData
{
    public float3 Value;
}