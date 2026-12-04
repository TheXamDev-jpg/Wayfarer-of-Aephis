using System.Collections;
using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Animator anim;
    [SerializeField] private float _attackDuration = 0.4f;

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

        yield return new WaitForSeconds(_attackDuration);

        anim.SetBool("isAttacking", false);
        _isAttacking = false;
    }
}