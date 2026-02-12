using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct EnemyMoveSystem : ISystem 
{
    public void OnUpdate(ref SystemState state) 
    {
        float timeDeltaTime = SystemAPI.Time.DeltaTime;
        
        float3 playerPos = float3.zero;
        
        foreach (var playerTransform in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<PlayerTag>())
        {
            playerPos = playerTransform.ValueRO.Position;
            break;
        }
        
        foreach(var (localTransform, moveSpeed, knockback) in 
                SystemAPI.Query<RefRW<LocalTransform>, RefRO<MoveSpeed>, RefRW<Knockback>>().WithAll<EnemyTag>()) 
        {
            float3 direction = playerPos - localTransform.ValueRO.Position;
            float distance = math.length(direction);

            if (distance > 0.1f)
            {
                direction = math.normalize(direction);
                localTransform.ValueRW.Position += direction * moveSpeed.ValueRO.Value * timeDeltaTime + knockback.ValueRO.Value * timeDeltaTime;
            }
            
            knockback.ValueRW.Value *= 0.85f;
        }
    }
}