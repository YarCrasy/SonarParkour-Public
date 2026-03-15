using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingView : MonoBehaviour
{
    public static LoadingView instance;
    [SerializeField] TextMeshProUGUI loadingText;
    [SerializeField] Slider loadingBar;
    [SerializeField] float textAnimationInterval = 0.5f;

    void Awake()
    {
        instance = this;

        if (loadingBar != null)
        {
            loadingBar.minValue = 0f;
            loadingBar.maxValue = 1f;
            loadingBar.value = 0f;
        }

        StartCoroutine(AnimateLoadingText());
    }

    void Update()
    {
        if (loadingBar != null)
            loadingBar.value = ScenesManager.LoadProgress;
    }

    IEnumerator AnimateLoadingText()
    {
        string[] frames = { "Cargando", "Cargando.", "Cargando..", "Cargando..." };
        int frameIndex = 0;

        while (true)
        {
            if (loadingText != null)
                loadingText.text = frames[frameIndex];

            frameIndex = (frameIndex + 1) % frames.Length;
            yield return new WaitForSeconds(textAnimationInterval);
        }
    }
}
