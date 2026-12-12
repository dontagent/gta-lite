using UnityEngine;

public static class WantedLevel
{
    public const int Max = 5;

    private static int _value;

    public static event System.Action<int> Changed;

    public static int Value => _value;

    public static void Add(int amount)
    {
        int next = _value + amount;
        _value = next < 0 ? 0 : (next > Max ? Max : next);
        Changed?.Invoke(_value);
    }

    public static void Decay(int amount = 1) => Add(-amount);
}
