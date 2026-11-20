using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private float _walkSpeed = 5f;
    [SerializeField] private Animator _animator;

    private InputAction _moveAction;
    private Vector3 _velocity;
    private Vector2 _desiredMove;
    private Vector2 _currentMove;
    private Vector3 _moveDirection;

    private void Start()
    {
        _moveAction = InputSystem.actions["Move"];
        _moveAction.Enable();
    }

    private void Update()
    {
        _desiredMove = _moveAction.ReadValue<Vector2>();
        _moveDirection = (transform.right * _desiredMove.x + transform.forward * _desiredMove.y).normalized;
        UpdateAnimation();
        UpdateMovement();
    }

    private void UpdateMovement()
    {
        _velocity.x = _moveDirection.x * _walkSpeed;
        _velocity.z = _moveDirection.z * _walkSpeed;
        //_characterController.Move(_velocity * Time.deltaTime);
        _characterController.SimpleMove(_velocity);
    }

    Vector2 _moveVelocity;
    private void UpdateAnimation()
    {
        _currentMove.x = Mathf.SmoothDamp(_currentMove.x, _desiredMove.x, ref _moveVelocity.x, 0.2f);
        _currentMove.y = Mathf.SmoothDamp(_currentMove.y, _desiredMove.y, ref _moveVelocity.y, 0.2f);
        _animator.SetFloat("MoveX", _currentMove.x);    
        _animator.SetFloat("MoveY", _currentMove.y);    
    }
}
