using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputHandler _input;
    [SerializeField] private float _moveSpeed = 2;

    private Vector2 _moveDirection;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (_input == null) return;
        
        if (_input.TouchHeld)
        {
            // calculate move direction
            _moveDirection = _input.TouchCurrentPosition - _input.TouchStartPosition;
            _moveDirection.Normalize();
        }
    }

    private void FixedUpdate()
    {
        if (_rigidbody == null) return;

        if (_input.TouchHeld)
        {
            // move in current move direction
            Vector3 _movement3D = new Vector3(_moveDirection.x, 0, _moveDirection.y).normalized;

            Vector3 offsetPos = _movement3D * _moveSpeed * Time.deltaTime;
            _rigidbody.MovePosition(_rigidbody.position + offsetPos);
        }
    }
}
