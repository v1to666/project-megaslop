using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPhysics : MonoBehaviour
{
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Transform _groundedCheck;
    [SerializeField] private LayerMask _ignoreLayer;

    private InputAction _jumpAction;

    private float _gravity = -20;
    private float _jumpHeight = 4;

    private float _verticalVelocity;
    private bool _isGrounded;

    private void Awake()
    {
        _jumpAction = PlayerInput.Instance.InputActions.Player.Jump;
    }

    private void Update()
    {
        CheckGrounded();
        ApplyGravity();
        Jump();

        _characterController.Move(Vector3.up * _verticalVelocity * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        if (_isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }

        _verticalVelocity += _gravity * Time.deltaTime;
    }

    private void Jump()
    {
        if (_jumpAction.WasPressedThisFrame() && _isGrounded)
        {
            _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }
    }

    private void CheckGrounded()
    {
        if (Physics.CheckSphere(_groundedCheck.position, .1f, ~_ignoreLayer, QueryTriggerInteraction.Ignore))
        {
            _isGrounded = true;
            return;
        }

        _isGrounded = false;
        return;
    }
}
