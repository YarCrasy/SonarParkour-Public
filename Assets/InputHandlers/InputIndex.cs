using UnityEngine;
using UnityEngine.EventSystems;

public class InputIndex : MonoBehaviour
{
    public static InputIndex instance;

    PlayerInputSystem inputActions;

    PlayerInputSystem.PlayerActions playerActions;
    PlayerInputSystem.UIActions uiActions;

    private void Awake()
    {
        instance = this;
        inputActions = new();

        playerActions = inputActions.Player;
        uiActions = inputActions.UI;
    }

    private void OnEnable()
    {
        playerActions.Enable();
        uiActions.Enable();
    }

    private void OnDisable()
    {
        playerActions.Disable();
        uiActions.Disable();
    }

    public Vector2 GetPlayerMove()
    {
        return playerActions.Move.ReadValue<Vector2>();
    }

    public bool GetPlayerJump()
    {
        return playerActions.Jump.WasPressedThisFrame();
    }

    public bool GetPlayerSprint()
    {
        return playerActions.Sprint.IsPressed();
    }

    public Vector2 GetPlayerLook()
    {
        return playerActions.Look.ReadValue<Vector2>();
    }

    public bool GetPlayerInteract()
    {
        return playerActions.Interact.WasPressedThisFrame();
    }
}
