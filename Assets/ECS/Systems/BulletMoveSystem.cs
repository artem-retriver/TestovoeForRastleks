using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;

public partial struct BulletMoveSystem : ISystem 
{
    public void OnUpdate(ref SystemState state)
    {
        float timeDeltaTime = SystemAPI.Time.DeltaTime;
        var entityCommandBuffer = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (localTransform, bullet, entity) in
                 SystemAPI.Query<RefRW<LocalTransform>, RefRW<Bullet>>().WithAll<BulletTag>().WithEntityAccess())
        {
            float3 direction = bullet.ValueRO.Direction;
            localTransform.ValueRW.Position += direction * bullet.ValueRO.Speed * timeDeltaTime;

            if (!direction.Equals(float3.zero))
            {
                localTransform.ValueRW.Rotation = quaternion.LookRotationSafe(direction, math.up());
            }
            
            bullet.ValueRW.Lifetime -= timeDeltaTime;
            
            if (bullet.ValueRO.Lifetime <= 0f)
            {
                entityCommandBuffer.DestroyEntity(entity);
            }
        }

        entityCommandBuffer.Playback(state.EntityManager);
        entityCommandBuffer.Dispose();
    }
}