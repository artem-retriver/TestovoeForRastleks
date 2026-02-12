using Unity.Entities;
using UnityEngine;

public class GameConfigAuthoring : MonoBehaviour
{
    public float EnemySpawnRate = 0.5f;
    public int MaxEnemies = 100;
    public float BulletRate = 0.2f;
    public float GrenadeRate = 1.5f;
}

public class GameConfigBaker : Baker<GameConfigAuthoring>
{
    public override void Bake(GameConfigAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);

        AddComponent(entity, new GameConfig
        {
            MaxEnemies = authoring.MaxEnemies,
            EnemySpawnRate = authoring.EnemySpawnRate,
            BulletRate = authoring.BulletRate,
            GrenadeRate = authoring.GrenadeRate,
        });
    }
}