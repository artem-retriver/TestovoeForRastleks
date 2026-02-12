using Unity.Entities;

public struct GameConfig : IComponentData 
{
    public float EnemySpawnRate;
    public int MaxEnemies;
    public float BulletRate;
    public float GrenadeRate;
}