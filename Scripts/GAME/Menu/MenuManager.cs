using System;
using UnityEngine;
using Unity.Services.Authentication;
using Unity.Services.Core;

public class MenuManager : MonoBehaviour
{
    private bool initialized = false;
    private bool eventsInitialized = false;

    private static MenuManager singleton = null;

    public static MenuManager Singleton
    {
        get 
        { 
            if(singleton == null)
            {
                singleton = FindFirstObjectByType<MenuManager>();
                singleton.Initialize();
            }
            return singleton;
        }
    }

    private void Initialize()
    {
        if(initialized) return;
        initialized = true;
    }

    private void OnDestroy()
    {
        if(singleton == this)
        {
            singleton = null;
        }
    }

    private void Awake()
    {
        //run sservices
        //ErrorMenu panel = (ErrorMenu)PanelManager.GetSingleton( "error");
        //panel.Open( "Something happened !!!",  "Cool");
        StartClientService();
    }

    public async void StartClientService()
    {
        PanelManager.CloseAll();
        PanelManager.Open("loading");
        try
        {
            if(UnityServices.State != ServicesInitializationState.Initialized)
            {
                var options = new InitializationOptions();
                options.SetProfile("default_profile");
                await UnityServices.InitializeAsync();
            }

            if(!eventsInitialized)
            {
                Setupevents();
            }

            if(AuthenticationService.Instance.SessionTokenExists)
            {
                SignInAnonymouslyAsync();
            }
            else
            {
                PanelManager.Open("auth");
            }
        }
        catch (Exception e)
        {
            ShowError(ErrorMenu.Action.StartService,  "Failed to conecct to the network.",  "Retry");

        }

    }

    public async void SignInAnonymouslyAsync()
    {
        PanelManager.Open("loading");
        try
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        catch (AuthenticationException e) 
        { 
            ShowError(ErrorMenu.Action.OpenAuthMenu,  "Failed to sign in.",  "Ok");

        }
        catch (RequestFailedException e)
        {
            ShowError(ErrorMenu.Action.OpenAuthMenu,  "Failed to conecct to the network",  "Retry");

        }
    }

    public async void SignInWithUsernameAndPasswordAsync(string username, string password)
    {
        try 
        {
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
        }
        catch (AuthenticationException e)
        {
            //if (printLog) { Debug.Log(e.Message); }
            ShowError(ErrorMenu.Action.OpenAuthMenu,  "Username or password is wrong.",  "Ok");
        }
        catch (RequestFailedException e)
        {
            //if (printLog) { Debug.Log(e.Message); }
            ShowError(ErrorMenu.Action.OpenAuthMenu,  "Failed to conecct to the network",  "Ok");

        }
    }

    public async void SignUpWithUsernameAndPasswordAsync(string username, string password)
    {
        try
        {
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
        }
        catch (AuthenticationException e)
        {
            //if (printLog) { Debug.Log(e.Message); }
            ShowError(ErrorMenu.Action.OpenAuthMenu,  "Failed to sign you up.",  "Ok");
        }
        catch (RequestFailedException e)
        {
            //if (printLog) { Debug.Log(e.Message); }
            ShowError(ErrorMenu.Action.SignIn,  "Failed to conecct to the network",  "Ok");

        }
    }

    public void SignOut()
    {
        AuthenticationService.Instance.SignOut();
        PanelManager.CloseAll();
        PanelManager.Open( "auth");
    }

    private void Setupevents()
    {
        eventsInitialized = true;
        AuthenticationService.Instance.SignedIn += () =>
        {
            SignInConfirmAsync();
        };
        AuthenticationService.Instance.SignedOut += () =>
        {
            PanelManager.CloseAll();
            PanelManager.Open( "auth");
        };
        AuthenticationService.Instance.Expired += () =>
        {
            SignInAnonymouslyAsync();
        };
    }

    private void ShowError(ErrorMenu.Action action = ErrorMenu.Action.None, string error = "", string button = "")
    {
        PanelManager.Close( "loading");
        ErrorMenu panel = (ErrorMenu)PanelManager.GetSingleton( "error");
        //panel.Open(action, error, button);
    }

    private async void SignInConfirmAsync()
    {
        try
        {
            if (string.IsNullOrEmpty(AuthenticationService.Instance.PlayerName))
            {
                await AuthenticationService.Instance.UpdatePlayerNameAsync("");
            }
            PanelManager.CloseAll();
            PanelManager.Open( "main");
        }
        catch (AuthenticationException e)
        {
            ShowError(ErrorMenu.Action.OpenAuthMenu,  "Failed to sign in.",  "Ok");
        }
    }
}
