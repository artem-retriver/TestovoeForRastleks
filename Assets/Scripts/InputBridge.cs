using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class InputBridge : MonoBehaviour
{
    [SerializeField] private FloatingJoystick joystick;

    private EntityManager _entityManager;
    private Entity _inputEntity;

    private void Start()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        var query = _entityManager.CreateEntityQuery(typeof(PlayerInputComponent));
        _inputEntity = query.GetSingletonEntity();
    }

    private void Update()
    {
        if (!_entityManager.Exists(_inputEntity))
            return;

        _entityManager.SetComponentData(_inputEntity, new PlayerInputComponent
        {
            Move = new float2(joystick.Horizontal, joystick.Vertical)
        });
    }
}