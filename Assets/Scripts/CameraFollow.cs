using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float smoothSpeed = 10f;

    private EntityManager _entityManager;
    private EntityQuery _playerQuery;

    private Vector3 _offset;
    private bool _isInitialized;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = Screen.currentResolution.refreshRate;
        
        var world = World.DefaultGameObjectInjectionWorld;
        _entityManager = world.EntityManager;

        _playerQuery = _entityManager.CreateEntityQuery(ComponentType.ReadOnly<PlayerTag>(),
            ComponentType.ReadOnly<LocalTransform>());
    }

    private void LateUpdate()
    {
        if (_playerQuery.IsEmpty)
            return;

        var player = _playerQuery.GetSingletonEntity();
        var playerTransform = _entityManager.GetComponentData<LocalTransform>(player);

        if (!_isInitialized)
        {
            _offset = transform.position - (Vector3)playerTransform.Position;
            _isInitialized = true;
        }

        Vector3 targetPosition = (Vector3)playerTransform.Position + _offset;

        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}