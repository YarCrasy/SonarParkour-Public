using System.Collections;
using System.Reflection;
using UnityEngine;

[DisallowMultipleComponent]
public class SonarDebugGizmos : MonoBehaviour
{
    [Header("References")]
    [SerializeField] MonoBehaviour sonarManager;

    [Header("Debug Options")]
    [SerializeField] bool showDebugGizmos = true;
    [SerializeField] Color gizmoColor = Color.cyan;

    static readonly string[] pulseCollectionMembers = { "ActivePulses", "activePulses", "Pulses", "pulses" };
    static readonly string[] pulseCollectionMethods = { "GetActivePulses", "GetPulses" };
    static readonly string[] pulseOriginMembers = { "origin", "Origin", "position", "Position", "center", "Center", "worldPosition", "WorldPosition" };
    static readonly string[] pulseStartTimeMembers = { "startTime", "StartTime", "spawnTime", "SpawnTime", "createdTime", "CreatedTime" };
    static readonly string[] pulseSpeedMembers = { "speed", "Speed", "pulseSpeed", "PulseSpeed" };
    static readonly string[] pulseMaxRadiusMembers = { "maxRadius", "MaxRadius", "pulseMaxRadius", "PulseMaxRadius" };
    static readonly string[] pulseActiveMembers = { "active", "Active", "isActive", "IsActive" };

    void Awake()
    {
        TryAutoAssignManager();
    }

    void OnValidate()
    {
        TryAutoAssignManager();
    }

    void OnDrawGizmos()
    {
        if (!showDebugGizmos || !Application.isPlaying)
            return;

        if (sonarManager == null)
            TryAutoAssignManager();

        if (sonarManager == null)
            return;

        if (!TryGetPulseCollection(sonarManager, out IEnumerable pulses))
            return;

        float managerSpeed = ReadFloat(sonarManager, pulseSpeedMembers, 0f);
        float managerMaxRadius = ReadFloat(sonarManager, pulseMaxRadiusMembers, -1f);

        Gizmos.color = gizmoColor;

        foreach (object pulse in pulses)
        {
            if (pulse == null || !IsPulseActive(pulse))
                continue;

            Vector3 origin = ReadVector3(pulse, pulseOriginMembers, sonarManager.transform.position);
            float startTime = ReadFloat(pulse, pulseStartTimeMembers, Time.time);
            float speed = ReadFloat(pulse, pulseSpeedMembers, managerSpeed);

            if (speed <= 0f)
                continue;

            float radius = (Time.time - startTime) * speed;
            if (radius < 0f)
                continue;

            float maxRadius = ReadFloat(pulse, pulseMaxRadiusMembers, managerMaxRadius);
            if (maxRadius > 0f && radius > maxRadius)
                continue;

            Gizmos.DrawWireSphere(origin, radius);
        }
    }

    void TryAutoAssignManager()
    {
        if (sonarManager != null)
            return;

        GameObject managerObject = GameObject.Find("SonarManager");
        if (managerObject != null)
        {
            Component byName = managerObject.GetComponent("SonarManager");
            if (byName is MonoBehaviour monoByName)
            {
                sonarManager = monoByName;
                return;
            }
        }

        MonoBehaviour[] allBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach (MonoBehaviour behaviour in allBehaviours)
        {
            if (behaviour != null && behaviour.GetType().Name == "SonarManager")
            {
                sonarManager = behaviour;
                return;
            }
        }
    }

    static bool TryGetPulseCollection(MonoBehaviour manager, out IEnumerable pulses)
    {
        for (int i = 0; i < pulseCollectionMembers.Length; i++)
        {
            if (TryGetMemberValue(manager, pulseCollectionMembers[i], out object value) && value is IEnumerable enumerable && !(value is string))
            {
                pulses = enumerable;
                return true;
            }
        }

        for (int i = 0; i < pulseCollectionMethods.Length; i++)
        {
            if (TryInvokeParameterless(manager, pulseCollectionMethods[i], out object value) && value is IEnumerable enumerable && !(value is string))
            {
                pulses = enumerable;
                return true;
            }
        }

        pulses = null;
        return false;
    }

    static bool IsPulseActive(object pulse)
    {
        for (int i = 0; i < pulseActiveMembers.Length; i++)
        {
            if (TryGetMemberValue(pulse, pulseActiveMembers[i], out object value) && value is bool isActive)
                return isActive;
        }

        return true;
    }

    static Vector3 ReadVector3(object source, string[] names, Vector3 fallback)
    {
        for (int i = 0; i < names.Length; i++)
        {
            if (!TryGetMemberValue(source, names[i], out object value))
                continue;

            if (value is Vector3 vector)
                return vector;

            if (value is Transform transform)
                return transform.position;
        }

        return fallback;
    }

    static float ReadFloat(object source, string[] names, float fallback)
    {
        for (int i = 0; i < names.Length; i++)
        {
            if (TryGetMemberValue(source, names[i], out object value) && TryConvertToFloat(value, out float parsed))
                return parsed;
        }

        return fallback;
    }

    static bool TryConvertToFloat(object value, out float parsed)
    {
        switch (value)
        {
            case float asFloat:
                parsed = asFloat;
                return true;
            case double asDouble:
                parsed = (float)asDouble;
                return true;
            case int asInt:
                parsed = asInt;
                return true;
            case uint asUInt:
                parsed = asUInt;
                return true;
            case long asLong:
                parsed = asLong;
                return true;
            case short asShort:
                parsed = asShort;
                return true;
            case byte asByte:
                parsed = asByte;
                return true;
            default:
                parsed = 0f;
                return false;
        }
    }

    static bool TryInvokeParameterless(object source, string methodName, out object value)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        MethodInfo[] methods = source.GetType().GetMethods(flags);
        for (int i = 0; i < methods.Length; i++)
        {
            MethodInfo method = methods[i];
            if (method.Name != methodName || method.GetParameters().Length != 0)
                continue;

            value = method.Invoke(source, null);
            return true;
        }

        value = null;
        return false;
    }

    static bool TryGetMemberValue(object source, string memberName, out object value)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        System.Type type = source.GetType();

        FieldInfo field = type.GetField(memberName, flags);
        if (field != null)
        {
            value = field.GetValue(source);
            return true;
        }

        PropertyInfo property = type.GetProperty(memberName, flags);
        if (property != null && property.GetIndexParameters().Length == 0)
        {
            value = property.GetValue(source);
            return true;
        }

        value = null;
        return false;
    }
}
