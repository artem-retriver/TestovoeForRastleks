using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct PlayerMoveSystem : ISystem
{
    private const float Speed = 3f;

    public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.HasSingleton<PlayerInputComponent>())
            return;

        var input = SystemAPI.GetSingleton<PlayerInputComponent>();
        float timeDeltaTime = SystemAPI.Time.DeltaTime;

        foreach (var localTransform in SystemAPI.Query<RefRW<LocalTransform>>().WithAll<PlayerTag>())
        {
            float3 move = new float3(input.Move.x, 0, input.Move.y);

            localTransform.ValueRW.Position += move * Speed * timeDeltaTime;

            if (math.lengthsq(move) > 0.001f)
            {
                localTransform.ValueRW.Rotation = quaternion.LookRotationSafe(move, math.up());
            }
        }
    }
}