using Unity.Entities;
using Unity.Transforms;

public partial struct KnockbackSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float timeDeltaTime = SystemAPI.Time.DeltaTime;

        foreach (var (localTransform, knockback) in SystemAPI.Query<RefRW<LocalTransform>, RefRW<Knockback>>())
        {
            localTransform.ValueRW.Position += knockback.ValueRW.Velocity * timeDeltaTime;
            knockback.ValueRW.Velocity *= 0.85f;
        }
    }
}