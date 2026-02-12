using Unity.Entities;

public partial struct DamageSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        var entityCommandBuffer = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (health, damage, knockback, entity) in
                 SystemAPI.Query<RefRW<Health>, RefRO<Damage>, RefRW<Knockback>>().WithEntityAccess())
        {
            knockback.ValueRW.Velocity += damage.ValueRO.Direction * 4f;
            health.ValueRW.Value -= damage.ValueRO.Value;

            if (health.ValueRO.Value <= 0)
            {
                entityCommandBuffer.DestroyEntity(entity);
            }
            else
            {
                entityCommandBuffer.RemoveComponent<Damage>(entity);
            }
        }

        entityCommandBuffer.Playback(state.EntityManager);
        entityCommandBuffer.Dispose();
    }
}