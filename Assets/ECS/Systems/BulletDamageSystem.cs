using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct BulletDamageSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float hitRadius = 0.5f;
        var entityCommandBuffer = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (bulletTransform, bullet, bulletEntity) in
                 SystemAPI.Query<RefRO<LocalTransform>, RefRO<Bullet>>().WithAll<BulletTag>().WithEntityAccess())
        {
            foreach (var (enemyTransform, enemyEntity) in
                     SystemAPI.Query<RefRO<LocalTransform>>().WithAll<EnemyTag>().WithEntityAccess())
            {
                float distance = math.distance(bulletTransform.ValueRO.Position, enemyTransform.ValueRO.Position);

                if (distance <= hitRadius)
                {
                    float3 direction = math.normalize(enemyTransform.ValueRO.Position - bulletTransform.ValueRO.Position);
                    
                    entityCommandBuffer.AddComponent(enemyEntity, new Damage
                    {
                        Value = bullet.ValueRO.Damage,
                        Direction = direction
                    });
                    
                    entityCommandBuffer.AddComponent(enemyEntity, new HitFlash
                    {
                        Timer = 0.1f
                    });
                    
                    entityCommandBuffer.DestroyEntity(bulletEntity);
                    break;
                }
            }
        }

        entityCommandBuffer.Playback(state.EntityManager);
        entityCommandBuffer.Dispose();
    }
}