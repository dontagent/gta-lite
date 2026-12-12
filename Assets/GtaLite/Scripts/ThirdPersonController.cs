using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float turnSpeed = 720f;
    [SerializeField] private float gravity = -20f;

    public bool ControlsEnabled { get; set; } = true;

    private CharacterController _controller;
    private InputAction _move;
    private InputAction _sprint;
    private Transform _camera;
    private float _verticalVelocity;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _move = InputSystem.actions ? InputSystem.actions.FindAction("Player/Move") : null;
        _sprint = InputSystem.actions ? InputSystem.actions.FindAction("Player/Sprint") : null;
    }

    private void Start()
    {
        Camera main = Camera.main;
        _camera = main ? main.transform : null;
    }

    private void Update()
    {
        if (!ControlsEnabled) return;

        Vector2 input = _move != null ? _move.ReadValue<Vector2>() : Vector2.zero;
        Vector3 direction = Vector3.zero;

        if (_camera && input.sqrMagnitude > 0.01f)
        {
            Vector3 forward = _camera.forward;
            forward.y = 0f;
            forward.Normalize();
            Vector3 right = _camera.right;
            right.y = 0f;
            right.Normalize();
            direction = forward * input.y + right * input.x;
            if (direction.sqrMagnitude > 1f) direction.Normalize();
        }

        float speed = _sprint != null && _sprint.IsPressed() ? sprintSpeed : moveSpeed;
        _verticalVelocity = _controller.isGrounded && _verticalVelocity < 0f
            ? -1f
            : _verticalVelocity + gravity * Time.deltaTime;

        Vector3 velocity = direction * speed + Vector3.up * _verticalVelocity;
        _controller.Move(velocity * Time.deltaTime);

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }
    }
}
