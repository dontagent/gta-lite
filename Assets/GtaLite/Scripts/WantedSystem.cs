using System.Collections;
using UnityEngine;

public class WantedSystem : MonoBehaviour
{
    [SerializeField] private float decayInterval = 15f;

    private void OnEnable() => StartCoroutine(DecayLoop());
    private void OnDisable() => StopAllCoroutines();

    private IEnumerator DecayLoop()
    {
        var wait = new WaitForSeconds(decayInterval);
        while (true)
        {
            yield return wait;
            if (WantedLevel.Value > 0) WantedLevel.Decay();
        }
    }
}
