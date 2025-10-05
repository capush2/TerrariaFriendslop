using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public enum PlayerActions
    {
        Up,
        Down,
        Left,
        Right,
        Jump,
        Interact,
        Dash,
    }

    public static InputManager Instance;

    public PlayerInputActions PlayerInputActions;

    public event EventHandler OnBindingsChanged;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        PlayerInputActions = new PlayerInputActions();
        if (!TryLoadPlayerInputActions())
        {
            SavePlayerInputActions();
        }
        PlayerInputActions.Player.Enable();
    }

    public bool TryLoadPlayerInputActions()
    {
        var rebinds = PlayerPrefs.GetString("rebinds");
        if (!string.IsNullOrEmpty(rebinds))
        {
            PlayerInputActions.LoadBindingOverridesFromJson(rebinds);
            return true;
        }
        return false;
    }

    public void SavePlayerInputActions()
    {
        var rebinds = PlayerInputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("rebinds", rebinds);
        OnBindingsChanged?.Invoke(this, EventArgs.Empty);
    }

    public List<InputAction> GetRebindableActions()
    {
        return new List<InputAction>()
        {
            PlayerInputActions.Player.Movement,
            PlayerInputActions.Player.Jump,
            PlayerInputActions.Player.Interact,
            PlayerInputActions.Player.Dash,
        };
    }

    public string GetButtonName(PlayerActions playerActions)
    {
        return playerActions switch
        {
            PlayerActions.Up => PlayerInputActions.Player.Movement.bindings[1].ToDisplayString(),
            PlayerActions.Down => PlayerInputActions.Player.Movement.bindings[2].ToDisplayString(),
            PlayerActions.Left => PlayerInputActions.Player.Movement.bindings[3].ToDisplayString(),
            PlayerActions.Right => PlayerInputActions.Player.Movement.bindings[4].ToDisplayString(),
            PlayerActions.Jump => PlayerInputActions.Player.Jump.GetBindingDisplayString(),
            PlayerActions.Interact => PlayerInputActions.Player.Interact.GetBindingDisplayString(),
            PlayerActions.Dash => PlayerInputActions.Player.Dash.GetBindingDisplayString(),
            _ => string.Empty,
        };
    }
}
