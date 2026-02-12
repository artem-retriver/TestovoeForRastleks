using UnityEngine;
using Unity.Entities;

public class GrenadeSpawnerAuthoring : MonoBehaviour
{
    public GameObject GrenadePrefab;
}

public class GrenadeSpawnerBaker : Baker<GrenadeSpawnerAuthoring>
{
    public override void Bake(GrenadeSpawnerAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);

        AddComponent(entity, new GrenadeSpawner
        {
            GrenadePrefab = GetEntity(authoring.GrenadePrefab, TransformUsageFlags.Dynamic),
        });
    }
}