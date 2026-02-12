using Unity.Entities;
using Unity.Mathematics;

public struct Health : IComponentData
{
    public int Value;
}

public struct Damage : IComponentData
{
    public int Value; 
    public float3 Direction;
}

public struct MoveSpeed : IComponentData
{
    public float Value;
}
