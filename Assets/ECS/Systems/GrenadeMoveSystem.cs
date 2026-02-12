using Unity.Entities;
using Unity.Transforms;

public partial struct GrenadeMoveSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float timeDeltaTime = SystemAPI.Time.DeltaTime;
        float gravity = 9.81f;

        foreach (var (localTransform, grenadeVelocity) in
                 SystemAPI.Query<RefRW<LocalTransform>, RefRW<GrenadeVelocity>>().WithAll<GrenadeTag>())
        {
            grenadeVelocity.ValueRW.Value.y -= gravity * timeDeltaTime;
            localTransform.ValueRW.Position += grenadeVelocity.ValueRW.Value * timeDeltaTime;
        }
    }
}