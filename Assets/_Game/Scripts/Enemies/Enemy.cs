using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class Enemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float _moveSpeed = 3f;
    [SerializeField, Min(0f)] private float _stoppingDistance = 1.2f;
    [SerializeField, Min(0.02f)] private float _destinationRefreshRate = 0.2f;

    private Transform _target;
    private NavMeshAgent _agent;
    private Health _health;
    private float _destinationTimer;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _health = GetComponent<Health>();

        _agent.speed = _moveSpeed;
        _agent.stoppingDistance = _stoppingDistance;
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.OnDied.AddListener(HandleDeath);
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnDied.RemoveListener(HandleDeath);
    }

    /// <summary>Called by EnemySpawner immediately after the enemy is instantiated.</summary>
    public void Initialize(Transform target)
    {
        _target = target;
        _destinationTimer = _destinationRefreshRate;

        if (_agent != null && _agent.isOnNavMesh)
            _agent.isStopped = false;
    }

    private void Update()
    {
        if (_target == null || _agent == null || !_agent.isOnNavMesh)
            return;

        _destinationTimer += Time.deltaTime;
        if (_destinationTimer < _destinationRefreshRate)
            return;

        _destinationTimer = 0f;
        _agent.SetDestination(_target.position);
    }

    private void HandleDeath()
    {
        Destroy(gameObject);
    }
}
