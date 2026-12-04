using UnityEngine;

public class PlayerSpriteFlip : MonoBehaviour
{
    [SerializeField] private PlayerMovement _movement;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private void LateUpdate()
    {
        if (_movement == null || _spriteRenderer == null) return;

        float x = _movement.FacingDirection.x;

        // Only change when facing left or right; up/down keeps the last flip
        if (x < 0f) _spriteRenderer.flipX = true;
        else if (x > 0f) _spriteRenderer.flipX = false;
    }
}