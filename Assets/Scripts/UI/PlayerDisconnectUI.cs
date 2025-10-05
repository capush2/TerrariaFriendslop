using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDisconnectUI : MonoBehaviour
{
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Camera disconnectCamera;

    private bool checkDisconnectCamera = false;

    private void Awake()
    {
        mainMenuButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.MainMenuScene);
        });
    }

    private void Start()
    {
        NetworkManager.Singleton.OnClientDisconnectCallback += NetworkManager_OnClientDisconnectCallback;
        Hide();
    }

    private void LateUpdate()
    {
        if (!checkDisconnectCamera)
        {
            return;
        }

        checkDisconnectCamera = false;
        if (FindObjectsOfType<Camera>().Length == 0)
        {
            disconnectCamera.gameObject.SetActive(true);
        }
    }

    private void NetworkManager_OnClientDisconnectCallback(ulong clientId)
    {
        Time.timeScale = 0;
        Show();
    }

    private void Show()
    {
        checkDisconnectCamera = true;
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        disconnectCamera.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if(NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientDisconnectCallback -= NetworkManager_OnClientDisconnectCallback;
        }
    }
}
