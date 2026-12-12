using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(ThirdPersonController))]
public class CarInteraction : MonoBehaviour
{
    [SerializeField] private FollowCamera followCamera;
    [SerializeField] private float enterRadius = 3.5f;

    public CarController CurrentCar { get; private set; }

    private ThirdPersonController _player;
    private CharacterController _character;
    private Renderer[] _renderers;
    private InputAction _interact;
    private HudController _hud;
    private string _keyHint = "E";

    private void Awake()
    {
        _player = GetComponent<ThirdPersonController>();
        _character = GetComponent<CharacterController>();
        _renderers = GetComponentsInChildren<Renderer>(true);
        _interact = InputSystem.actions ? InputSystem.actions.FindAction("Player/Interact") : null;
        if (_interact != null) _keyHint = _interact.GetBindingDisplayString();
        _hud = FindAnyObjectByType<HudController>();
    }

    private void Update()
    {
        if (CurrentCar)
        {
            SetPrompt($"{_keyHint} - aractan in");
            if (_interact != null && _interact.WasPressedThisFrame()) ExitCar();
            return;
        }

        CarController car = FindNearestCar();
        SetPrompt(car ? $"{_keyHint} - araca bin" : "");
        if (car && _interact != null && _interact.WasPressedThisFrame()) EnterCar(car);
    }

    private CarController FindNearestCar()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, enterRadius);
        foreach (Collider hit in hits)
        {
            CarController car = hit.GetComponentInParent<CarController>();
            if (car && !car.ControlsEnabled) return car;
        }
        return null;
    }

    private void EnterCar(CarController car)
    {
        CurrentCar = car;
        car.ControlsEnabled = true;
        _player.ControlsEnabled = false;
        _character.enabled = false;
        SetVisible(false);
        if (followCamera)
        {
            followCamera.SetTarget(car.transform);
            followCamera.SetMode(FollowCamera.Mode.Driving);
        }
    }

    private void ExitCar()
    {
        CarController car = CurrentCar;
        CurrentCar = null;
        if (car) car.ControlsEnabled = false;

        Vector3 exit = car ? car.transform.position + car.transform.right * 2.2f : transform.position;
        transform.position = exit;
        _character.enabled = true;
        SetVisible(true);
        _player.ControlsEnabled = true;
        if (followCamera)
        {
            followCamera.SetTarget(transform);
            followCamera.SetMode(FollowCamera.Mode.OnFoot);
        }
    }

    private void SetVisible(bool visible)
    {
        foreach (Renderer renderer in _renderers)
        {
            if (renderer) renderer.enabled = visible;
        }
    }

    private void SetPrompt(string text)
    {
        if (_hud) _hud.SetPrompt(text);
    }
}
