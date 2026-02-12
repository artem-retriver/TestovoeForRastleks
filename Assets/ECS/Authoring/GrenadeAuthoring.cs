using Unity.Entities;
using UnityEngine;

public class GrenadeAuthoring : MonoBehaviour
{
    public int Damage = 4;
    public float Radius = 3f;
    public float FuseTime = 2f;
}

public class GrenadeBaker : Baker<GrenadeAuthoring>
{
    public override void Bake(GrenadeAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new Grenade
        {
            Damage = authoring.Damage,
            Radius = authoring.Radius,
            FuseTime = authoring.FuseTime,
            Timer = 0f
        });
        
        AddComponent<GrenadeTag>(entity);
    }
}