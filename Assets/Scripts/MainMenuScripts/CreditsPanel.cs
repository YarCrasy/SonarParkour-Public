using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class CreditsPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject panelRoot;
    [SerializeField] Button closeButton;
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI bodyText;

    [Header("Content")]
    [SerializeField] string title = "CREDITS";
    [SerializeField, TextArea(6, 20)] string credits =
        "SONAR PARKOUR\n\n" +
        "Proyecto Unity de parkour con sistema sonar.\n\n" +
        "Musica de fondo:\n" +
        "Techno Battle Themes\n" +
        "Ruta: Assets/ExternalAssets/Techno Battle Themes\n\n" +
        "Pulsa ESC o Cerrar para volver al menu.";

    [SerializeField] bool allowEscapeToClose = true;

    bool initialized;

    public bool IsVisible => panelRoot != null && panelRoot.activeSelf;

    void Awake()
    {
        EnsureBuilt();
        Hide();
    }

    void Update()
    {
        if (!allowEscapeToClose || !IsVisible || Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Hide();
    }

    public void Show()
    {
        EnsureBuilt();
        if (panelRoot == null)
            return;

        panelRoot.SetActive(true);
        RefreshText();

        if (EventSystem.current != null && closeButton != null)
            EventSystem.current.SetSelectedGameObject(closeButton.gameObject);
    }

    public void Hide()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public static CreditsPanel GetOrCreate()
    {
        return FindFirstObjectByType<CreditsPanel>(FindObjectsInactive.Include);
    }

    void EnsureBuilt()
    {
        if (initialized)
            return;

        if (panelRoot == null || closeButton == null || titleText == null || bodyText == null)
        {
            Debug.LogWarning(
                "CreditsPanel no tiene todas las referencias asignadas en escena. " +
                "Asigna panelRoot, closeButton, titleText y bodyText.");
            return;
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(Hide);
            closeButton.onClick.AddListener(Hide);
        }

        RefreshText();
        initialized = true;
    }

    void RefreshText()
    {
        if (titleText != null)
            titleText.text = title;

        if (bodyText != null)
            bodyText.text = credits;
    }

}
