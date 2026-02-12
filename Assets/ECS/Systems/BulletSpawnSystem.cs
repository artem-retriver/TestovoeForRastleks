using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct BulletSpawnSystem : ISystem
{
    private float _timer;

    public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.HasSingleton<GameConfig>() || !SystemAPI.HasSingleton<BulletSpawner>())
            return;

        _timer += SystemAPI.Time.DeltaTime;
        
        ref var gameConfig = ref SystemAPI.GetSingletonRW<GameConfig>().ValueRW;
        
        if (_timer < gameConfig.BulletRate)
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
        bool found = false;

        foreach (var localTransform in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<EnemyTag>())
        {
            float distance = math.distance(playerPos, localTransform.ValueRO.Position);
            float weight = 1f / (distance + 0.1f);

            current += weight;

            if (current >= random)
            {
                targetPos = localTransform.ValueRO.Position;
                found = true;
                break;
            }
        }

        if (!found)
            return;

        var spawner = SystemAPI.GetSingleton<BulletSpawner>();
        Entity bullet = state.EntityManager.Instantiate(spawner.BulletPrefab);

        state.EntityManager.SetComponentData(bullet, LocalTransform.FromPosition(playerPos));

        float3 direction = math.normalize(targetPos - playerPos);
        Bullet bulletDirection = state.EntityManager.GetComponentData<Bullet>(bullet);
        bulletDirection.Direction = direction;
        
        state.EntityManager.SetComponentData(bullet, bulletDirection);
    }
}