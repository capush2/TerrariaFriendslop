using System;
using UnityEngine;
using UnityEngine.UI;

public class CharacterColorSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject selectBackground;
    [SerializeField] private int colorId;
    [SerializeField] private Image image;
    [SerializeField] private Button button;

    private void Awake()
    {
        button.onClick.AddListener(() =>
        {
            GameManagerMultiplayer.Instance.ChangePlayerColor(colorId);
        });
    }

    private void Start()
    {
        GameManagerMultiplayer.Instance.OnPlayerDataNetworkListChanged += GameManagerMultiplayer_OnPlayerDataNetworkListChanged;
        image.color = GameManagerMultiplayer.Instance.GetPlayerColor(colorId);

        UpdateIsSelected();
    }

    private void GameManagerMultiplayer_OnPlayerDataNetworkListChanged(object sender, EventArgs e)
    {
        UpdateIsSelected();
    }

    private void UpdateIsSelected()
    {
        selectBackground.SetActive(GameManagerMultiplayer.Instance.GetPlayerData().colorId == colorId);
    }

    private void OnDestroy()
    {
        GameManagerMultiplayer.Instance.OnPlayerDataNetworkListChanged -= GameManagerMultiplayer_OnPlayerDataNetworkListChanged;
    }
}
