using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Camera _camera;

    private float _movementSpeed = 5f;
    private float _jumpForce = 10f;

    private InputAction _moveAction;
    private InputAction _jumpAction;

    private float _acceleration = 30f;

    private float _turnSmoothTime = 0.1f;
    private float _turnSmoothVelocity;

    private Vector3 _currentVelocity;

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
        Vector3 targetVelocity = Vector3.zero;

        if (inputVector.magnitude > 0.01f)
        {
            float targetAngle = Mathf.Atan2(inputVector.x, inputVector.y) * Mathf.Rad2Deg + _camera.transform.rotation.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, _turnSmoothTime);

            _characterController.transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 targetDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            targetVelocity = targetDirection * _movementSpeed;
        }

        _currentVelocity = Vector3.MoveTowards(_currentVelocity, targetVelocity, _acceleration * Time.deltaTime);
        _characterController.Move(_currentVelocity * Time.deltaTime);
    }

    private void Jump()
    {

    }
}