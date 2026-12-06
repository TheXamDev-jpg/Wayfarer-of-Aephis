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
    [SerializeField] private float _range = 0.8f;    // distance in front
    [SerializeField] private float _radius = 0.5f;
    [SerializeField] private LayerMask _enemyLayers;

    private bool _isAttacking;

    public void Attack()
    {
        if (_isAttacking) return;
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
        Collider[] hits = Physics.OverlapSphere(GetHitCenter(), _radius, _enemyLayers);
        var damaged = new HashSet<Health>(); // one hit per enemy, even with several colliders

        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health != null && damaged.Add(health))
                health.TakeDamage(_damage);
        }
    }

    private Vector3 GetHitCenter()
    {
        Vector2 facing = _movement != null ? _movement.FacingDirection : Vector2.down;
        return transform.position + new Vector3(facing.x, 0f, facing.y) * _range;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetHitCenter(), _radius);
    }
}