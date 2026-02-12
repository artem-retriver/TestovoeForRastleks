using Unity.Entities;
using UnityEngine;

public class InputBootstrap : MonoBehaviour
{
    private void Awake()
    {
        var world = World.DefaultGameObjectInjectionWorld;
        var entityManager = world.EntityManager;

        var entity = entityManager.CreateEntity(typeof(PlayerInputComponent));
        entityManager.SetName(entity, "PlayerInputSingleton");
    }
}