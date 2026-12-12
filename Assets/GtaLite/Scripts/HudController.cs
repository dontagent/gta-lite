using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [SerializeField] private Text speedText;
    [SerializeField] private Text promptText;
    [SerializeField] private Text wantedText;
    [SerializeField] private CarInteraction player;

    private void OnEnable() => WantedLevel.Changed += HandleWantedChanged;
    private void OnDisable() => WantedLevel.Changed -= HandleWantedChanged;

    private void Start() => HandleWantedChanged(WantedLevel.Value);

    private void Update()
    {
        if (!player) return;

        CarController car = player.CurrentCar;
        speedText.text = car ? $"{Mathf.RoundToInt(Mathf.Abs(car.CurrentSpeed) * 3.6f)} km/h" : "";
    }

    public void SetPrompt(string text)
    {
        if (promptText) promptText.text = text;
    }

    private void HandleWantedChanged(int value)
    {
        if (wantedText) wantedText.text = value > 0 ? new string('*', value) : "";
    }
}
