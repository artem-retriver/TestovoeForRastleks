using Unity.Entities;
using UnityEngine;

public class BulletAuthoring : MonoBehaviour
{
    public float Speed = 20f;
    public int Damage = 2;
    public float Lifetime = 2f;
}

public class BulletBaker : Baker<BulletAuthoring>
{
    public override void Bake(BulletAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        
        AddComponent<BulletTag>(entity);
        
        AddComponent(entity, new Bullet
        {
            Speed = authoring.Speed,
            Damage = authoring.Damage,
            Lifetime = authoring.Lifetime
        });
    }
}