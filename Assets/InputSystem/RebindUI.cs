using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RebindUI : MonoBehaviour
{
    [SerializeField] private Transform verticalLayout;
    [SerializeField] private GameObject rebindOverlay;
    [SerializeField] private TextMeshProUGUI rebindText;

    [SerializeField] private RebindActionUI rebindActionUIPrefab;

    [SerializeField] private PauseMenuUI pauseMenuUI;
    [SerializeField] private Button backButton;

    private void Awake()
    {
        backButton.onClick.AddListener(() =>
        {
            pauseMenuUI.Show();
            Hide();
        });
    }

    private void Start()
    {
        List<InputAction> rebindableActions = InputManager.Instance.GetRebindableActions();
        foreach (InputAction action in rebindableActions)
        {
            RebindActionUI rebindActionUI = Instantiate(rebindActionUIPrefab, verticalLayout);
            rebindActionUI.rebindOverlay = rebindOverlay;
            rebindActionUI.RebindText = rebindText;
            rebindActionUI.InputAction = action;
            rebindActionUI.bindingId = action.bindings[0].id.ToString();
        }
        Hide();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        InputManager.Instance.PlayerInputActions.Player.Disable();
        InputManager.Instance.TryLoadPlayerInputActions();
    }

    private void Hide()
    {
        gameObject.SetActive(false);
        InputManager.Instance.SavePlayerInputActions();
        InputManager.Instance.PlayerInputActions.Player.Enable();
    }
}
