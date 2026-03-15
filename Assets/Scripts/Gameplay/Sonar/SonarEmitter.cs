using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class SonarEmitter : MonoBehaviour
{
    [Header("Pulse Settings")]
    [SerializeField] float pulseSpeed = 10f;
    [SerializeField] float pulseThickness = 0.5f;
    [SerializeField] float pulseMaxRadius = 50f;
    [SerializeField, Min(0.1f)] float pulseFadePower = 1.5f;
    [SerializeField, Range(1, 3)] int pulseCount = 1;
    [SerializeField] float pulseDelay = 0.1f;

    void Update()
    {
        if (InputIndex.instance == null)
            return;

        if (InputIndex.instance.GetPlayerInteract())
            StartCoroutine(EmitPulseBurst());
    }

    IEnumerator EmitPulseBurst()
    {
        int burstCount = Mathf.Clamp(pulseCount, 1, 3);
        float delay = Mathf.Max(0f, pulseDelay);

        for (int i = 0; i < burstCount; i++)
        {
            if (SonarManager.Instance != null)
                SonarManager.Instance.EmitPulse(transform.position, pulseSpeed, pulseThickness, pulseMaxRadius, pulseFadePower);

            if (i < burstCount - 1 && delay > 0f)
                yield return new WaitForSeconds(delay);
        }
    }
}
