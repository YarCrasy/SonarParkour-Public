using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ButtonsBehaviour : MonoBehaviour
{
    [Header("Credits")]
    [SerializeField] GameObject creditsPanel;

    GameObject lastValid;
    bool pointerDeselected;

    void Update()
    {
        if (EventSystem.current == null)
            return;

        var current = EventSystem.current.currentSelectedGameObject;
        bool pointerPressed = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;

        if (current != null)
        {
            lastValid = current;
            pointerDeselected = false;
            return;
        }

        if (pointerPressed)
        {
            pointerDeselected = true;
            return;
        }

        if (pointerDeselected && !HasNavigationInputThisFrame())
            return;

        if (lastValid != null)
        {
            pointerDeselected = false;
            EventSystem.current.SetSelectedGameObject(lastValid);
        }
    }

    public void StartGame()
    {
        ScenesManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        ScenesManager.QuitGame();
    }

    public void ToggleCredits()
    { 
        creditsPanel.SetActive(!creditsPanel.activeSelf);
    }

    public void OpenSettings()
    {
        ScenesManager.LoadScene("MainMenuScene");
    }

    static bool HasNavigationInputThisFrame()
    {
        if (Keyboard.current != null && 
            (Keyboard.current.tabKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame ||
            Keyboard.current.leftArrowKey.wasPressedThisFrame ||
            Keyboard.current.rightArrowKey.wasPressedThisFrame ||
            Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.aKey.wasPressedThisFrame ||
            Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.dKey.wasPressedThisFrame)) return true;
        else if (Gamepad.current != null &&
                (Gamepad.current.dpad.up.wasPressedThisFrame ||
                Gamepad.current.dpad.down.wasPressedThisFrame ||
                Gamepad.current.dpad.left.wasPressedThisFrame ||
                Gamepad.current.dpad.right.wasPressedThisFrame)) return true;
        return false;
    }
}
