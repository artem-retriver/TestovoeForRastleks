using Unity.Entities;
using UnityEngine;

public class BulletSpawnerAuthoring : MonoBehaviour
{
    public GameObject BulletPrefab;
}

public class BulletSpawnerBaker : Baker<BulletSpawnerAuthoring>
{
    public override void Bake(BulletSpawnerAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);

        AddComponent(entity, new BulletSpawner
        {
            BulletPrefab = GetEntity(authoring.BulletPrefab, TransformUsageFlags.Dynamic)
        });
    }
}
