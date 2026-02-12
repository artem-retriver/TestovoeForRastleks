using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct GrenadeExplodeSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float timeDeltaTime = SystemAPI.Time.DeltaTime;
        var entityCommandBuffer = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (localTransform, grenade, grenadeEntity) in
                 SystemAPI.Query<RefRO<LocalTransform>, RefRW<Grenade>>().WithAll<GrenadeTag>().WithEntityAccess())
        {
            grenade.ValueRW.Timer += timeDeltaTime;

            if (grenade.ValueRW.Timer < grenade.ValueRW.FuseTime)
                continue;

            float3 explosionPos = localTransform.ValueRO.Position;
            
            foreach (var (enemyTransform, enemyEntity) in
                     SystemAPI.Query<RefRO<LocalTransform>>().WithAll<EnemyTag>().WithEntityAccess())
            {
                float distance = math.distance(explosionPos, enemyTransform.ValueRO.Position);

                if (distance > grenade.ValueRO.Radius)
                    continue;

                float3 direction = math.normalize(enemyTransform.ValueRO.Position - explosionPos);
                
                entityCommandBuffer.AddComponent(enemyEntity, new Damage
                {
                    Value = grenade.ValueRO.Damage,
                    Direction = direction
                });
                
                entityCommandBuffer.AddComponent(enemyEntity, new HitFlash
                {
                    Timer = 0.15f
                });
            }
            
            entityCommandBuffer.DestroyEntity(grenadeEntity);
        }

        entityCommandBuffer.Playback(state.EntityManager);
        entityCommandBuffer.Dispose();
    }
}