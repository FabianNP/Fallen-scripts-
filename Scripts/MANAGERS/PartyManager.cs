using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Authentication;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance; 
    //public List<string> partyPlayers = new List<string>();
    //public string hostID;
    Lobby currentLobby;
    private float heartbeatTimer;
    private float lobbyPollTimer;
    void Awake()
    {
        Instance = this;
    }
    async void Start()
    {
        await CreateParty();
    }
    void Update()
    {
        HandleHeartbeat();
        HandleLobbyPolling();
    }
    async Task CreateParty()
    {
        /*hostID = "Player";
        partyPlayers.Add(hostID);*/
        string playerID = AuthenticationService.Instance.PlayerId;
        CreateLobbyOptions options = new CreateLobbyOptions
        {
            IsPrivate = false,
            Player = new Player
            {
                Data = new Dictionary<string, PlayerDataObject>
                {
                    {"PlayerID", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, playerID)}
                }
            }
        };

        currentLobby = await LobbyService.Instance.CreateLobbyAsync("PartyLobby", 4, options);
        Debug.Log("Party Lobby created!..." + currentLobby.Id);
    }
    void HandleHeartbeat()
    {
        if (currentLobby != null)
        {
            heartbeatTimer -= Time.deltaTime;
            if (heartbeatTimer <= 0f)
            {
                heartbeatTimer = 15f;
                LobbyService.Instance.SendHeartbeatPingAsync(currentLobby.Id);
            }
        }
    }

    async void HandleLobbyPolling()
    {
        if(currentLobby == null) return;
        lobbyPollTimer -= Time.deltaTime;
        if (lobbyPollTimer <= 0f)
        {
            lobbyPollTimer = 3f;
            currentLobby = await LobbyService.Instance.GetLobbyAsync(currentLobby.Id);
            //Debug.Log("Player in party " + currentLobby.Players.Count);
        }
        
    }
    
    public async Task JoinPartyByCode(string code)
    {
        currentLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(code);
        Debug.Log("Joined Party by Code!..." + currentLobby.Id);
    }

    public async Task LeaveParty()
    {
        await LobbyService.Instance.RemovePlayerAsync(currentLobby.Id, AuthenticationService.Instance.PlayerId);
        currentLobby = null;
    }
}