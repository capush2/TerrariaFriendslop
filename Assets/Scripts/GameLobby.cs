using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameLobby : MonoBehaviour
{

    public static GameLobby Instance;

    public event EventHandler OnCreateLobbyStarted;
    public event EventHandler OnCreateLobbyFailed;
    public event EventHandler OnJoinStarted;
    public event EventHandler OnQuickJoinFailed;
    public event EventHandler OnCodeJoinFailed;

    private Lobby joinedLobby;
    private float heartbeatTimer;
    private const float HEARTBEAT_TIMER_MAX = 15f;
    private const string KEY_RELAY_JOIN_CODE = "RelayJoinCode";
    private void Awake()
    {
        Instance = this;

        DontDestroyOnLoad(gameObject);

        InitiazeUnityAuthentication();
    }

    private async void InitiazeUnityAuthentication()
    {
        if(UnityServices.State != ServicesInitializationState.Initialized)
        {
            InitializationOptions options = new();
            options.SetProfile(Random.Range(0,10000).ToString());
            await UnityServices.InitializeAsync();

            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    private void Update()
    {
        HandleHeartBeat();
    }

    private void HandleHeartBeat()
    {
        if (IsLobbyHost())
        {
            heartbeatTimer -= Time.deltaTime;
            if(heartbeatTimer <= 0)
            {
                heartbeatTimer = HEARTBEAT_TIMER_MAX;

                LobbyService.Instance.SendHeartbeatPingAsync(joinedLobby.Id);
            }
        }
    }

    private bool IsLobbyHost()
    {
        return joinedLobby != null && joinedLobby.HostId == AuthenticationService.Instance.PlayerId;
    }

    private async Task<Allocation> AllocateRelay()
    {
        try
        {
            return await RelayService.Instance.CreateAllocationAsync(GameManagerMultiplayer.MAX_PLAYER_AMOUNT - 1);
        }
        catch(RelayServiceException ex)
        {
            Debug.LogException(ex);
            return default;
        }
    }

    private Task<string> GetRelayJoinCode(Allocation allocation)
    {
        try
        {
            return RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        }
        catch (RelayServiceException ex)
        {
            Debug.LogException(ex);
            return default;
        }
    }

    private Task<JoinAllocation> JoinRelay(string joinCode)
    {
        try
        {
            return RelayService.Instance.JoinAllocationAsync(joinCode);
        }
        catch(RelayServiceException ex)
        {
            Debug.LogException(ex);
            return default;
        }
    }

    public async void CreateLobby(string lobbyName, bool isPrivate)
    {
        OnCreateLobbyStarted?.Invoke(this, EventArgs.Empty);
        try
        {
            joinedLobby = await LobbyService.Instance.CreateLobbyAsync(lobbyName, GameManagerMultiplayer.MAX_PLAYER_AMOUNT, new CreateLobbyOptions()
            {
                IsPrivate = isPrivate,
            });

            Allocation allocation = await AllocateRelay();

            string relayJoinCode = await GetRelayJoinCode(allocation);

            await LobbyService.Instance.UpdateLobbyAsync(joinedLobby.Id, new UpdateLobbyOptions()
            {
                Data = new Dictionary<string, DataObject>
                {
                    { KEY_RELAY_JOIN_CODE, new DataObject(DataObject.VisibilityOptions.Member, relayJoinCode) },
                }
            });

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(new RelayServerData(allocation, "dtls"));

            GameManagerMultiplayer.Instance.StartHost();
            Loader.LoadNetwork(Loader.Scene.CharacterSelectScene);
        }
        catch (LobbyServiceException ex)
        {
            Debug.LogException(ex);
            OnCreateLobbyFailed?.Invoke(this, EventArgs.Empty);
        }
    }

    public async void QuickJoin()
    {
        OnJoinStarted?.Invoke(this, EventArgs.Empty);
        try
        {
            joinedLobby = await LobbyService.Instance.QuickJoinLobbyAsync();

            await StartClient();
        }
        catch(LobbyServiceException ex)
        {
            Debug.LogException(ex);
            OnQuickJoinFailed?.Invoke(this, EventArgs.Empty);
        }
    }

    public async void JoinWithCode(string lobbyCode)
    {
        OnJoinStarted?.Invoke(this, EventArgs.Empty);
        try
        {
            joinedLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyCode);

            await StartClient();
        }
        catch (LobbyServiceException ex)
        {
            Debug.LogException(ex);
            OnCodeJoinFailed?.Invoke(this, EventArgs.Empty);
        }
    }

    private async Task StartClient()
    {
        string relayJoinCode = joinedLobby.Data[KEY_RELAY_JOIN_CODE].Value;

        JoinAllocation joinAllocation = await JoinRelay(relayJoinCode);

        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(new RelayServerData(joinAllocation, "dtls"));

        GameManagerMultiplayer.Instance.StartClient();
    }

    public async void DeleteLobby()
    {
        if (joinedLobby == null)
        {
            return;
        }

        try
        {
            await LobbyService.Instance.DeleteLobbyAsync(joinedLobby.Id);
        }
        catch (LobbyServiceException ex)
        {
            Debug.LogException(ex);
        }
    }
    public async void LeaveLobby()
    {
        if (joinedLobby == null)
        {
            return;
        }

        try
        {
            await LobbyService.Instance.RemovePlayerAsync(joinedLobby.Id, AuthenticationService.Instance.PlayerId);
            joinedLobby = null;
        }
        catch (LobbyServiceException ex)
        {
            Debug.LogException(ex);
        }
    }
    public async void KickPlayer(string playerId)
    {
        if (!IsLobbyHost())
        {
            return;
        }

        try
        {
            await LobbyService.Instance.RemovePlayerAsync(joinedLobby.Id, playerId);
        }
        catch (LobbyServiceException ex)
        {
            Debug.LogException(ex);
        }
    }

    public Lobby GetLobby()
    {
        return joinedLobby;
    }
}
