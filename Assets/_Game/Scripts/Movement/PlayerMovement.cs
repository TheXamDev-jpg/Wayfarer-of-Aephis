using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputHandler _input;
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private bool _lockToFourDirections = true;
    [SerializeField] private float _axisSwitchBias = 1.2f; 
    [SerializeField] private float _deadZone = 20f;
    [SerializeField] private InputActionReference _attackAction;

    public Vector2 FacingDirection { get; private set; } = Vector2.down;
    public bool IsMoving { get; private set; }
    
    public Animator anim;

    public Player_Combat player_Combat;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        IsMoving = false;
        if (_input == null || !_input.TouchHeld) return;

        Vector2 drag = _input.TouchCurrentPosition - _input.TouchStartPosition;

        // Ignore tiny movements. FacingDirection keeps its last value.
        if (drag.magnitude < _deadZone) return;

        FacingDirection = _lockToFourDirections
            ? SnapToFourDirections(drag)
            : drag.normalized;

        IsMoving = true;
    }

    private void FixedUpdate()
    {
        if (_rigidbody == null || !IsMoving) return;

        Vector3 movement = new Vector3(FacingDirection.x, 0f, FacingDirection.y);

        _rigidbody.MovePosition(_rigidbody.position + movement * _moveSpeed * Time.fixedDeltaTime);
    }

    private void LateUpdate()
    {
        if (anim != null)
            anim.SetBool("isMoving", IsMoving);
    }

    private Vector2 SnapToFourDirections(Vector2 input)
    {
        float x = Mathf.Abs(input.x);
        float y = Mathf.Abs(input.y);

        // The axis you're NOT on has to win by a margin before we switch to it
        bool currentlyHorizontal = FacingDirection.x != 0f;
        bool horizontal = currentlyHorizontal
            ? y <= x * _axisSwitchBias
            : x > y * _axisSwitchBias;

        return horizontal
            ? new Vector2(Mathf.Sign(input.x), 0f)
            : new Vector2(0f, Mathf.Sign(input.y));
    }

    private void OnEnable()
    {
        if (_attackAction == null) return;

        _attackAction.action.performed += OnAttack;
        _attackAction.action.Enable();
    }

    private void OnDisable()
    {
        if (_attackAction == null) return;

        _attackAction.action.performed -= OnAttack;
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (player_Combat != null)
            player_Combat.Attack();
    }
}