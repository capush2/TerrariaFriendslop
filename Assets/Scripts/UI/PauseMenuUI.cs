using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : NetworkBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button bindingsButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button mainMenuButton;

    [SerializeField] private RebindUI rebindUI;

    private void Awake()
    {
        resumeButton.onClick.AddListener(() =>
        {
            Hide();
        });
        bindingsButton.onClick.AddListener(() =>
        {
            rebindUI.Show();
            Hide();
        });
        resetButton.onClick.AddListener(() =>
        {
            Debug.Log("PlaceHolder");
        });
        mainMenuButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.MainMenuScene);
        });
    }

    private void Start()
    {
        InputManager.Instance.PlayerInputActions.Player.Escape.performed += PlayerActions_Escape_Performed;
        Hide();

        if (!IsServer)
        {
            resetButton.interactable = false;
        }
    }

    private void PlayerActions_Escape_Performed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (gameObject.activeSelf)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }

    public override void OnDestroy()
    {
        InputManager.Instance.PlayerInputActions.Player.Escape.performed -= PlayerActions_Escape_Performed;
    }
}
