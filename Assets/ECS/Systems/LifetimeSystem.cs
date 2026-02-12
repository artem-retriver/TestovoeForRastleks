using Unity.Entities;

public partial struct LifetimeSystem : ISystem 
{
    public void OnUpdate(ref SystemState state)
    {
        float timeDeltaTime = SystemAPI.Time.DeltaTime;
        var entityManager = state.EntityManager;

        foreach(var (life,e) in SystemAPI.Query<RefRW<Lifetime>>().WithEntityAccess())
        {
            life.ValueRW.Value -= timeDeltaTime;

            if (life.ValueRO.Value <= 0)
            {
                entityManager.DestroyEntity(e);
            }
        }
    }
}