using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Relay;
using Unity.Services.CloudSave;
//using Unity.Services.Economy;

public class ServicesManager : MonoBehaviour
{
    public static ServicesManager Instance;

    public bool IsInitialized { get; private set; }

    private async void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        await InitializeServices();
    }

    async Task InitializeServices()
    {
        Debug.Log("Initializing Unity Services...");

        await UnityServices.InitializeAsync();

        Debug.Log("Unity Services Initialized");

        IsInitialized = true;
    }

    public async Task SignInAnonymously()
    {
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

            Debug.Log("Signed in anonymously: " + AuthenticationService.Instance.PlayerId);
        }
    }

    public void SignOut()
    {
        AuthenticationService.Instance.SignOut();
    }
}