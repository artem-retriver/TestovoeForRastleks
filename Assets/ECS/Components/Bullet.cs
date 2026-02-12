using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;

public struct Bullet : IComponentData
{
    public float Speed;
    public int Damage;
    public float3 Direction;
    public float Lifetime;
}

public struct BulletSpawner : IComponentData
{
    public Entity BulletPrefab;
}