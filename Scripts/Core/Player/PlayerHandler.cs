using System;
using UnityEngine;

public class PlayerHandler : MonoBehaviour
{
    private PlayerInputActions _playerInputActions;
    public event Action<Vector2> OnMove;
    public event Action OnJump; 
    public event Action OnMoveStopped;
    
    private void Awake()
    {
        _playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        _playerInputActions.Enable();
        _playerInputActions.Player.Enable();
        _playerInputActions.Player.@Movement.performed += ctx => OnMove?.Invoke(ctx.ReadValue<Vector2>());
        _playerInputActions.Player.@Movement.canceled += _ => OnMoveStopped?.Invoke();
        _playerInputActions.Player.@Jump.performed += _ => OnJump?.Invoke();
    }

    private void OnDisable()
    {
        _playerInputActions.Disable();
        _playerInputActions.Player.Disable();
        _playerInputActions.Player.@Movement.performed -= ctx => OnMove?.Invoke(ctx.ReadValue<Vector2>());
        _playerInputActions.Player.@Movement.canceled -= _ => OnMoveStopped?.Invoke();
        _playerInputActions.Player.@Jump.performed -= _ => OnJump?.Invoke();
    }
}
