using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct GrenadeSpawnSystem : ISystem
{
    private float _timer;

    public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.HasSingleton<GameConfig>() ||  !SystemAPI.HasSingleton<GrenadeSpawner>())
            return;

        float timeDeltaTime = SystemAPI.Time.DeltaTime;
        _timer += timeDeltaTime;
        
        ref var cfg = ref SystemAPI.GetSingletonRW<GameConfig>().ValueRW;
        
        if (_timer < cfg.GrenadeRate)
            return;

        _timer = 0f;
        
        float3 playerPos = float3.zero;
        bool playerFound = false;

        foreach (var localTransform in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<PlayerTag>())
        {
            playerPos = localTransform.ValueRO.Position;
            playerFound = true;
            break;
        }

        if (!playerFound)
            return;
        
        float totalWeight = 0f;

        foreach (var localTransform in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<EnemyTag>())
        {
            float distance = math.distance(playerPos, localTransform.ValueRO.Position);
            totalWeight += 1f / (distance + 0.1f);
        }

        if (totalWeight <= 0f)
            return;

        float random = UnityEngine.Random.Range(0f, totalWeight);
        float current = 0f;

        float3 targetPos = float3.zero;
        bool targetFound = false;

        foreach (var localTransform in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<EnemyTag>())
        {
            float distance = math.distance(playerPos, localTransform.ValueRO.Position);
            float weight = 1f / (distance + 0.1f);

            current += weight;

            if (current >= random)
            {
                targetPos = localTransform.ValueRO.Position;
                targetFound = true;
                break;
            }
        }

        if (!targetFound)
            return;

        var spawner = SystemAPI.GetSingleton<GrenadeSpawner>();
        Entity grenade = state.EntityManager.Instantiate(spawner.GrenadePrefab);

        state.EntityManager.SetComponentData(grenade, LocalTransform.FromPosition(playerPos));
        
        float3 start = playerPos;
        float3 target = targetPos;

        float gravity = 9.81f;
        float flightTime = 1.2f;

        float3 delta = target - start;

        float3 velocity;
        velocity.x = delta.x / flightTime;
        velocity.z = delta.z / flightTime;
        velocity.y = (delta.y + 0.5f * gravity * flightTime * flightTime) / flightTime;

        state.EntityManager.AddComponentData(grenade, new GrenadeVelocity
        {
            Value = velocity
        });
    }
}