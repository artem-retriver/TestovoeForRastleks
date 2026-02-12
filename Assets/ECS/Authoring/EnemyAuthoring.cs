using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using UnityEngine;

public class EnemyAuthoring : MonoBehaviour
{
    public float MoveSpeed = 2f;

    class Baker : Baker<EnemyAuthoring>
    {
        public override void Bake(EnemyAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            
            AddComponent<EnemyTag>(entity);
            
            AddComponent(entity, new Health
            {
                Value = 5
            });
            
            AddComponent(entity, new MoveSpeed
            {
                Value = authoring.MoveSpeed
            });
            
            AddComponent(entity, new Knockback
            {
                Value = float3.zero
            });
            
            AddComponent(entity, new URPMaterialPropertyBaseColor
            {
                Value = new float4(1, 0, 0, 1)
            });
        }
    }
}
