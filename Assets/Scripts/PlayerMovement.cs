using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private float _walkSpeed = 5f;
    [SerializeField] private Animator _animator;

    private InputAction _moveAction;
    private Vector3 _velocity;

    private void Start()
    {
        _moveAction = InputSystem.actions["Move"];
        _moveAction.Enable();
    }

    private void Update()
    {
        var moveInput = _moveAction.ReadValue<Vector2>();
        var moveDirection = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized;
        _velocity.x = moveDirection.x * _walkSpeed;
        _velocity.z = moveDirection.z * _walkSpeed;
        _characterController.Move(_velocity * Time.deltaTime);

        _animator.SetFloat("WalkSpeed", moveDirection.magnitude * _walkSpeed);
    }
}
