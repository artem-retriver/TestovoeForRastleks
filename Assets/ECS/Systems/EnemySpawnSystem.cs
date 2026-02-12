using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct EnemySpawnSystem : ISystem
{
    private float _timer;

    public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.HasSingleton<GameConfig>() || !SystemAPI.HasSingleton<EnemySpawner>())
            return;
        
        var spawner = SystemAPI.GetSingleton<EnemySpawner>();

        _timer += SystemAPI.Time.DeltaTime;
        
        ref var gameConfig = ref SystemAPI.GetSingletonRW<GameConfig>().ValueRW;

        int alive = SystemAPI.QueryBuilder().WithAll<EnemyTag>().Build().CalculateEntityCount();

        if (alive >= gameConfig.MaxEnemies || _timer < gameConfig.EnemySpawnRate)
            return;

        _timer = 0f;
        
        float3 playerPos = float3.zero;
        
        foreach (var localTransform in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<PlayerTag>())
        {
            playerPos = localTransform.ValueRO.Position;
            break;
        }

        float3 spawnPos = playerPos + new float3(UnityEngine.Random.Range(-15f, 15f), 0, UnityEngine.Random.Range(-15f, 15f));
        
        Entity enemy = state.EntityManager.Instantiate(spawner.EnemyPrefab);

        state.EntityManager.SetComponentData(enemy, LocalTransform.FromPosition(spawnPos));
    }
}