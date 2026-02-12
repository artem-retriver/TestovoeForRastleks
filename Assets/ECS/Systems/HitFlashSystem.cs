using Unity.Entities;
using Unity.Rendering;
using Unity.Mathematics;

public partial struct HitFlashSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float timeDeltaTime = SystemAPI.Time.DeltaTime;
        var entityCommandBuffer = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (flash, color, entity) in
                 SystemAPI.Query<RefRW<HitFlash>, RefRW<URPMaterialPropertyBaseColor>>().WithEntityAccess())
        {
            flash.ValueRW.Timer -= timeDeltaTime;
            color.ValueRW.Value = new float4(1, 1, 1, 1);

            if (flash.ValueRO.Timer <= 0)
            {
                color.ValueRW.Value = new float4(1, 0, 0, 1);
                entityCommandBuffer.RemoveComponent<HitFlash>(entity);
            }
        }

        entityCommandBuffer.Playback(state.EntityManager);
        entityCommandBuffer.Dispose();
    }
}