using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 22f;
    [SerializeField] private float reverseSpeed = 6f;
    [SerializeField] private float accel = 12f;
    [SerializeField] private float brakeDecel = 8f;
    [SerializeField] private float maxTurnRate = 90f;

    public bool ControlsEnabled { get; set; }

    public float CurrentSpeed => _speed;

    private Rigidbody _rb;
    private InputAction _move;
    private float _speed;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _move = InputSystem.actions ? InputSystem.actions.FindAction("Player/Move") : null;
    }

    private void FixedUpdate()
    {
        Vector2 input = ControlsEnabled && _move != null ? _move.ReadValue<Vector2>() : Vector2.zero;
        float throttle = input.y;
        float steer = input.x;

        if (Mathf.Abs(throttle) > 0.05f)
        {
            float target = throttle > 0f ? maxSpeed : -reverseSpeed;
            _speed = Mathf.MoveTowards(_speed, target, accel * Mathf.Abs(throttle) * Time.fixedDeltaTime);
        }
        else
        {
            _speed = Mathf.MoveTowards(_speed, 0f, brakeDecel * Time.fixedDeltaTime);
        }

        Vector3 forward = transform.forward;
        Vector3 planar = new Vector3(forward.x, 0f, forward.z).normalized;
        Vector3 velocity = planar * _speed;
        velocity.y = _rb.linearVelocity.y;
        _rb.linearVelocity = velocity;

        float steerFactor = Mathf.Clamp01(Mathf.Abs(_speed) / 10f);
        float turn = steer * maxTurnRate * steerFactor * Time.fixedDeltaTime * Mathf.Sign(_speed);
        _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, turn, 0f));
    }
}
