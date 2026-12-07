using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public sealed class EnemySpawner : MonoBehaviour
{
    [Header("Scene References")]
    [Tooltip("Player root Transform. If empty, the spawner finds the object with PlayerMovement.")]
    [SerializeField] private Transform _player;
    [SerializeField] private Enemy[] _enemyPrefabs;
    [SerializeField] private Transform _spawnedEnemiesParent;

    [Header("Spawn Rules")]
    [SerializeField, Min(0.1f)] private float _initialSpawnInterval = 4f;
    [SerializeField, Min(0f)] private float _minimumSpawnDistance = 8f;
    [SerializeField, Min(0.1f)] private float _maximumSpawnDistance = 13f;
    [SerializeField, Min(0.1f)] private float _navMeshSampleDistance = 3f;
    [SerializeField, Min(0.05f)] private float _spawnClearanceRadius = 0.65f;
    [SerializeField] private LayerMask _blockingLayers;
    [SerializeField, Min(1)] private int _maxActiveEnemies = 8;
    [SerializeField, Min(1)] private int _spawnPositionAttempts = 12;

    [Header("Difficulty Scaling")]
    [SerializeField, Min(1f)] private float _difficultyStepSeconds = 30f;
    [SerializeField, Min(0f)] private float _intervalReductionPerStep = 0.25f;
    [SerializeField, Min(0.1f)] private float _minimumSpawnInterval = 1.25f;

    private readonly HashSet<Enemy> _aliveEnemies = new HashSet<Enemy>();
    private Coroutine _spawnCoroutine;
    private float _elapsedDifficultyTime;
    private float _currentSpawnInterval;

    private void Awake()
    {
        _currentSpawnInterval = Mathf.Max(_initialSpawnInterval, _minimumSpawnInterval);

        if (_player == null)
        {
            PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();
            if (playerMovement != null)
                _player = playerMovement.transform;
        }

        if (_spawnedEnemiesParent == null)
        {
            GameObject container = new GameObject("Spawned Enemies");
            _spawnedEnemiesParent = container.transform;
        }
    }

    private void Start()
    {
        if (_player == null)
            Debug.LogError("EnemySpawner: no player found. Assign the Player root Transform in the Inspector.", this);
        if (_enemyPrefabs == null || _enemyPrefabs.Length == 0)
            Debug.LogError("EnemySpawner: assign at least one Enemy prefab.", this);

        StartSpawning();
    }

    private void Update()
    {
        _elapsedDifficultyTime += Time.deltaTime;
        if (_difficultyStepSeconds <= 0f || _elapsedDifficultyTime < _difficultyStepSeconds)
            return;

        _elapsedDifficultyTime = 0f;
        _currentSpawnInterval = Mathf.Max(
            _minimumSpawnInterval,
            _currentSpawnInterval - _intervalReductionPerStep);
    }

    public void StartSpawning()
    {
        if (_spawnCoroutine == null && isActiveAndEnabled)
            _spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        if (_spawnCoroutine == null)
            return;

        StopCoroutine(_spawnCoroutine);
        _spawnCoroutine = null;
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(_currentSpawnInterval);
            RemoveDestroyedEnemies();

            if (_player == null || _enemyPrefabs == null || _enemyPrefabs.Length == 0)
                continue;
            if (_aliveEnemies.Count >= _maxActiveEnemies)
                continue;
            if (!TryGetSpawnPosition(out Vector3 spawnPosition))
                continue;

            SpawnRandomEnemy(spawnPosition);
        }
    }

    private void SpawnRandomEnemy(Vector3 position)
    {
        Enemy prefab = _enemyPrefabs[Random.Range(0, _enemyPrefabs.Length)];
        if (prefab == null)
        {
            Debug.LogWarning("EnemySpawner: one of the enemy prefab slots is empty.", this);
            return;
        }

        Enemy enemy = Instantiate(prefab, position, Quaternion.identity, _spawnedEnemiesParent);
        if (enemy == null)
            return;

        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        if (agent == null || !agent.isOnNavMesh)
        {
            Debug.LogError("Spawned enemy has no active NavMeshAgent on the NavMesh. Check its prefab and baked NavMesh.", enemy);
            Destroy(enemy.gameObject);
            return;
        }

        enemy.Initialize(_player);
        _aliveEnemies.Add(enemy);
    }

    private bool TryGetSpawnPosition(out Vector3 result)
    {
        result = Vector3.zero;
        if (_player == null)
            return false;

        for (int attempt = 0; attempt < _spawnPositionAttempts; attempt++)
        {
            Vector2 direction2D = Random.insideUnitCircle.normalized;
            if (direction2D.sqrMagnitude < 0.01f)
                direction2D = Vector2.right;

            float distance = Random.Range(_minimumSpawnDistance, _maximumSpawnDistance);
            Vector3 candidate = _player.position + new Vector3(direction2D.x, 0f, direction2D.y) * distance;

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, _navMeshSampleDistance, NavMesh.AllAreas))
                continue;

            // A sphere overlap checks the full clearance volume, not just a point at floor level.
            bool blocked = Physics.CheckSphere(
                hit.position + Vector3.up * _spawnClearanceRadius,
                _spawnClearanceRadius,
                _blockingLayers,
                QueryTriggerInteraction.Ignore);

            if (blocked)
                continue;

            result = hit.position;
            return true;
        }

        return false;
    }

    private void RemoveDestroyedEnemies()
    {
        _aliveEnemies.RemoveWhere(enemy => enemy == null);
    }

    private void OnDisable()
    {
        StopSpawning();
    }

    private void OnDrawGizmosSelected()
    {
        if (_player == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_player.position, _minimumSpawnDistance);
        Gizmos.DrawWireSphere(_player.position, _maximumSpawnDistance);
    }
}
