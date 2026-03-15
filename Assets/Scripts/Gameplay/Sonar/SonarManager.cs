using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class SonarManager : MonoBehaviour
{
    public static SonarManager Instance { get; private set; }

    public const int MAX_PULSES = 8;

    static readonly int SonarOriginsId = Shader.PropertyToID("_SonarOrigins");
    static readonly int SonarStartTimesId = Shader.PropertyToID("_SonarStartTimes");
    static readonly int SonarParamsId = Shader.PropertyToID("_SonarParams");
    static readonly int SonarCountId = Shader.PropertyToID("_SonarCount");

    readonly List<SonarPulse> activePulses = new(MAX_PULSES);
    readonly Vector4[] shaderOrigins = new Vector4[MAX_PULSES];
    readonly float[] shaderStartTimes = new float[MAX_PULSES];
    readonly Vector4[] shaderParams = new Vector4[MAX_PULSES];

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void OnDisable()
    {
        ClearShaderGlobals();
    }

    void Update()
    {
        RemoveExpiredPulses();
        UploadPulsesToShader();
    }

    public void EmitPulse(Vector3 origin, float speed, float thickness, float maxRadius, float fadePower = 1f)
    {
        if (activePulses.Count >= MAX_PULSES)
            activePulses.RemoveAt(0);

        SonarPulse pulse = new()
        {
            origin = origin,
            startTime = Time.time,
            speed = speed,
            thickness = thickness,
            maxRadius = maxRadius,
            fadePower = Mathf.Max(0.1f, fadePower)
        };

        activePulses.Add(pulse);
    }

    void RemoveExpiredPulses()
    {
        for (int i = activePulses.Count - 1; i >= 0; i--)
        {
            SonarPulse pulse = activePulses[i];
            float radius = (Time.time - pulse.startTime) * pulse.speed;

            if (radius > pulse.maxRadius)
                activePulses.RemoveAt(i);
        }
    }

    void UploadPulsesToShader()
    {
        int count = activePulses.Count;

        for (int i = 0; i < MAX_PULSES; i++)
        {
            shaderOrigins[i] = Vector4.zero;
            shaderStartTimes[i] = 0f;
            shaderParams[i] = Vector4.zero;
        }

        for (int i = 0; i < count; i++)
        {
            SonarPulse pulse = activePulses[i];
            shaderOrigins[i] = new Vector4(pulse.origin.x, pulse.origin.y, pulse.origin.z, 0f);
            shaderStartTimes[i] = pulse.startTime;
            shaderParams[i] = new Vector4(pulse.speed, pulse.thickness, pulse.maxRadius, pulse.fadePower);
        }

        Shader.SetGlobalVectorArray(SonarOriginsId, shaderOrigins);
        Shader.SetGlobalFloatArray(SonarStartTimesId, shaderStartTimes);
        Shader.SetGlobalVectorArray(SonarParamsId, shaderParams);
        Shader.SetGlobalInt(SonarCountId, count);
    }

    void ClearShaderGlobals()
    {
        for (int i = 0; i < MAX_PULSES; i++)
        {
            shaderOrigins[i] = Vector4.zero;
            shaderStartTimes[i] = 0f;
            shaderParams[i] = Vector4.zero;
        }

        Shader.SetGlobalVectorArray(SonarOriginsId, shaderOrigins);
        Shader.SetGlobalFloatArray(SonarStartTimesId, shaderStartTimes);
        Shader.SetGlobalVectorArray(SonarParamsId, shaderParams);
        Shader.SetGlobalInt(SonarCountId, 0);
    }
}
