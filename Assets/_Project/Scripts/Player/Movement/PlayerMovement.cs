using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private PlayerCamera _camera;

    private float _movementSpeed = 10f;
    private float _jumpForce = 10f;

    private InputAction _moveAction;
    private InputAction _jumpAction;

    private void Awake()
    {
        _moveAction = PlayerInput.Instance.InputActions.Player.Move;
        _jumpAction = PlayerInput.Instance.InputActions.Player.Jump;
    }

    private void Update()
    {
        Move();

        if (_jumpAction.WasPressedThisFrame())
        {
            Jump();
        }
    }

    private void Move()
    {
        Vector2 inputVector = _moveAction.ReadValue<Vector2>();

        Vector3 targetDirection = _camera.transform.right * inputVector.x + _camera.transform.forward * inputVector.y;
        Vector3 targetVelocity = targetDirection * _movementSpeed;

        _characterController.Move(targetVelocity * Time.deltaTime);
    }

    private void Jump()
    {
        
    }
}