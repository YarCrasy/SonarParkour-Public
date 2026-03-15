using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RunTimerService
{
    const string BestRunPrefKey = "BestRunSeconds";
    const string GameSceneName = "GameScene";
    const string GameOverSceneName = "GameOverScene";
    const string TimeContainerName = "TimeTxt";
    const string RecordContainerName = "RecordTxt";
    const string ValueChildName = "Value";

    static float runStartRealtime;
    static bool runActive;

    public static float LastRunSeconds { get; private set; }
    public static float BestRunSeconds { get; private set; } = float.PositiveInfinity;
    public static bool HasBestRun => !float.IsPositiveInfinity(BestRunSeconds);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Initialize()
    {
        LoadBestRun();
        runActive = false;
        LastRunSeconds = 0f;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == GameSceneName)
            StartRun();
        else if (scene.name == GameOverSceneName)
            UpdateGameOverTexts();
    }

    static void StartRun()
    {
        runStartRealtime = Time.realtimeSinceStartup;
        runActive = true;
    }

    public static void CompleteRun()
    {
        if (!runActive)
            return;

        LastRunSeconds = Mathf.Max(0f, Time.realtimeSinceStartup - runStartRealtime);
        runActive = false;

        if (LastRunSeconds <= 0f)
            return;

        if (!HasBestRun || LastRunSeconds < BestRunSeconds)
        {
            BestRunSeconds = LastRunSeconds;
            PlayerPrefs.SetFloat(BestRunPrefKey, BestRunSeconds);
            PlayerPrefs.Save();
        }
    }

    static void LoadBestRun()
    {
        if (PlayerPrefs.HasKey(BestRunPrefKey))
            BestRunSeconds = PlayerPrefs.GetFloat(BestRunPrefKey);
        else
            BestRunSeconds = float.PositiveInfinity;
    }

    static void UpdateGameOverTexts()
    {
        TextMeshProUGUI usedTimeValue = FindValueText(TimeContainerName);
        if (usedTimeValue != null)
            usedTimeValue.text = FormatSeconds(LastRunSeconds);

        TextMeshProUGUI recordValue = FindValueText(RecordContainerName);
        if (recordValue != null)
            recordValue.text = HasBestRun ? FormatSeconds(BestRunSeconds) : "--:--:--";
    }

    static TextMeshProUGUI FindValueText(string containerName)
    {
        GameObject container = GameObject.Find(containerName);
        if (container == null)
            return null;

        Transform valueTransform = container.transform.Find(ValueChildName);
        if (valueTransform != null && valueTransform.TryGetComponent(out TextMeshProUGUI valueText))
            return valueText;

        return container.GetComponent<TextMeshProUGUI>();
    }

    static string FormatSeconds(float seconds)
    {
        float clamped = Mathf.Max(0f, seconds);
        int hours = Mathf.FloorToInt(clamped / 3600f);
        int minutes = Mathf.FloorToInt((clamped % 3600f) / 60f);
        int secs = Mathf.FloorToInt(clamped % 60f);
        int centiseconds = Mathf.FloorToInt((clamped - Mathf.Floor(clamped)) * 100f);
        return $"{hours:00}:{minutes:00}:{secs:00}:{centiseconds:00}";
    }
}
