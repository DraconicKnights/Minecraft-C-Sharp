using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerHandler))]
public class PlayerController : MonoBehaviour
{
    [Header("Player Movement Control Values")]
    [SerializeField] private float PlayerSpeed = 5f;
    [SerializeField] private float PlayerJumpForce = 7f;
    [SerializeField] private float GroundCheckDistance = 0.2f;
    [SerializeField] private LayerMask GroundLayer;
    
    private PlayerHandler _playerHandler;
    private Rigidbody _rigidbody;
    private Vector2 _moveInput;
    private bool _isGrounded;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _playerHandler = GetComponent<PlayerHandler>();
    }

    private void OnEnable()
    {
        _playerHandler.OnMove += HandleMovementInput;
        _playerHandler.OnJump += HandleJump;
        _playerHandler.OnMoveStopped += HandleMoveStop;
    }

    private void OnDisable()
    {
        _playerHandler.OnMove -= HandleMovementInput;
        _playerHandler.OnJump -= HandleJump;
        _playerHandler.OnMoveStopped -= HandleMoveStop;
    }

    private void FixedUpdate()
    {
        ApplyMovement();
        CheckGrounded();
    }

    private void HandleMovementInput(Vector2 input)
    {
        _moveInput = input;
    }

    private void HandleMoveStop()
    {
        _moveInput = Vector2.zero;
    }

    private void HandleJump()
    {
        if (_isGrounded)
        {
            _rigidbody.velocity = new Vector3(_rigidbody.velocity.x, PlayerJumpForce, _rigidbody.velocity.z);
        }
    }

    private void ApplyMovement()
    {
        Vector3 moveDirection = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0) * new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
        Vector3 velocity = moveDirection * PlayerSpeed;
        _rigidbody.velocity = new Vector3(velocity.x, _rigidbody.velocity.y, velocity.z);
    }

    private void CheckGrounded()
    {
        _isGrounded = Physics.Raycast(transform.position, Vector3.down, GroundCheckDistance, GroundLayer);
    }
}