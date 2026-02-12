using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Entities;

public class GameConfigUI : MonoBehaviour
{
    [Header("Input Fields")]
    public TMP_InputField maxEnemiesInput;
    public TMP_InputField enemySpawnRateInput;
    public TMP_InputField bulletRateInput;
    public TMP_InputField grenadeRateInput;

    [Header("Current Counts")]
    public Text currentEnemiesText;
    public Text currentBulletsText;
    public Text currentGrenadesText;

    private Entity _gameConfigEntity;
    private EntityManager _entityManager;

    private bool _initialized;

    private void Awake()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        
        maxEnemiesInput.onEndEdit.AddListener(OnMaxEnemiesChanged);
        enemySpawnRateInput.onEndEdit.AddListener(OnEnemySpawnRateChanged);
        bulletRateInput.onEndEdit.AddListener(OnBulletRateChanged);
        grenadeRateInput.onEndEdit.AddListener(OnGrenadeRateChanged);
    }

    private void Update()
    {
        if (_gameConfigEntity == Entity.Null)
        {
            var query = _entityManager.CreateEntityQuery(typeof(GameConfig));

            if (!query.IsEmpty)
            {
                _gameConfigEntity = query.GetSingletonEntity();
            }
            else
            {
                return;
            }
        }
        
        if (!_initialized)
        {
            var gameConfig = _entityManager.GetComponentData<GameConfig>(_gameConfigEntity);

            maxEnemiesInput.text = gameConfig.MaxEnemies.ToString();
            enemySpawnRateInput.text = gameConfig.EnemySpawnRate.ToString("F2");
            bulletRateInput.text = gameConfig.BulletRate.ToString("F2");
            grenadeRateInput.text = gameConfig.GrenadeRate.ToString("F2");

            _initialized = true;
        }
        
        int enemyCount = _entityManager.CreateEntityQuery(typeof(EnemyTag)).CalculateEntityCount();
        int bulletCount = _entityManager.CreateEntityQuery(typeof(Bullet)).CalculateEntityCount();
        int grenadeCount = _entityManager.CreateEntityQuery(typeof(GrenadeVelocity)).CalculateEntityCount();

        currentEnemiesText.text = $"Enemies: {enemyCount}";
        currentBulletsText.text = $"Bullets: {bulletCount}";
        currentGrenadesText.text = $"Grenades: {grenadeCount}";
    }

    private void OnMaxEnemiesChanged(string value)
    {
        UpdateIntConfig(value, (ref GameConfig gameConfig, int val) =>
        {
            gameConfig.MaxEnemies = Mathf.Max(1, val);
        });
    }

    private void OnEnemySpawnRateChanged(string value)
    {
        UpdateFloatConfig(value, (ref GameConfig gameConfig, float val) =>
        {
            gameConfig.EnemySpawnRate = Mathf.Max(0.01f, val);
        });
    }

    private void OnBulletRateChanged(string value)
    {
        UpdateFloatConfig(value, (ref GameConfig gameConfig, float val) =>
        {
            gameConfig.BulletRate = Mathf.Max(0.01f, val);
        });
    }

    private void OnGrenadeRateChanged(string value)
    {
        UpdateFloatConfig(value, (ref GameConfig gameConfig, float val) =>
        {
            gameConfig.GrenadeRate = Mathf.Max(0.01f, val);
        });
    }

    private delegate void IntConfigUpdater(ref GameConfig gameConfig, int value);
    private delegate void FloatConfigUpdater(ref GameConfig gameConfig, float value);

    private void UpdateIntConfig(string value, IntConfigUpdater updater)
    {
        if (_gameConfigEntity == Entity.Null)
            return;

        if (!int.TryParse(value, out int val))
            return;

        var cfg = _entityManager.GetComponentData<GameConfig>(_gameConfigEntity);
        updater(ref cfg, val);
        _entityManager.SetComponentData(_gameConfigEntity, cfg);
    }

    private void UpdateFloatConfig(string value, FloatConfigUpdater updater)
    {
        if (_gameConfigEntity == Entity.Null)
            return;

        if (!float.TryParse(value, out float val))
            return;

        var cfg = _entityManager.GetComponentData<GameConfig>(_gameConfigEntity);
        updater(ref cfg, val);
        _entityManager.SetComponentData(_gameConfigEntity, cfg);
    }
}