using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Animator anim;
    [SerializeField] private PlayerMovement _movement;

    [Header("Timing")]
    [SerializeField] private float _attackDuration = 0.4f;
    [SerializeField] private float _hitDelay = 0.2f; // when the swing connects

    [Header("Hit Area")]
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _range = 0.8f;    // distance to the left or right
    [SerializeField] private float _radius = 0.5f;
    [SerializeField] private LayerMask _enemyLayers;

    private bool _isAttacking;
    private float _lastHorizontal = 1f;   // 1 = right, -1 = left (sprite faces right by default)
    private float _attackSide = 1f;       // side locked in when the attack starts

    private void Awake()
    {
        if (_movement == null)
            _movement = GetComponentInParent<PlayerMovement>();

        if (_movement == null)
            Debug.LogWarning("Player_Combat: no PlayerMovement found, defaulting to facing right.", this);
    }

    private void Update()
    {
        // Remember the last left/right direction. Up and down are ignored.
        if (_movement == null) return;

        float x = _movement.FacingDirection.x;
        if (x > 0.1f) _lastHorizontal = 1f;
        else if (x < -0.1f) _lastHorizontal = -1f;
    }

    public void Attack()
    {
        if (_isAttacking) return;

        _attackSide = _lastHorizontal; // lock the side so turning mid-swing doesn't move the hitbox
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        _isAttacking = true;
        anim.SetBool("isAttacking", true);

        yield return new WaitForSeconds(_hitDelay);
        DealDamage();
        yield return new WaitForSeconds(Mathf.Max(0f, _attackDuration - _hitDelay));

        anim.SetBool("isAttacking", false);
        _isAttacking = false;
    }

    private void DealDamage()
    {
        Collider[] hits = Physics.OverlapSphere(GetHitCenter(_attackSide), _radius, _enemyLayers);
        var damaged = new HashSet<Health>(); // one hit per enemy, even with several colliders

        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health != null && damaged.Add(health))
                health.TakeDamage(_damage);
        }
    }

    private Vector3 GetHitCenter(float side)
    {
        return transform.position + Vector3.right * side * _range;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        // In Play mode, show the side the player last faced. In edit mode, show the right side.
        float side = Application.isPlaying ? (_isAttacking ? _attackSide : _lastHorizontal) : 1f;
        Gizmos.DrawWireSphere(GetHitCenter(side), _radius);
    }
}