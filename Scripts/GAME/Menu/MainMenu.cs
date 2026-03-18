using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.Services.Authentication;
using Unity.Services.Friends;
using UnityEditor.PackageManager;

public class MainMenu : Panel
{
    [SerializeField] public TextMeshProUGUI nameText = null;
    [SerializeField] public Button logoutButton = null;
    [SerializeField] public Button friendsButton = null;
    [SerializeField] public Button renameButton = null;
    [SerializeField] public Button customizationButton = null;

    private bool isFriendServiceInitialized = false;

    public override void Initialize()
    {
        if (IsInitialized) return;
        logoutButton.onClick.AddListener(SignOut);
        friendsButton.onClick.AddListener(Friends);
        renameButton.onClick.AddListener(RenamePlayer);
        customizationButton.onClick.AddListener(Customization);
        base.Initialize();
    }

    public override void Open()
    {
        friendsButton.interactable = isFriendServiceInitialized;
        UpdatePlayerNameUI();
        if(isFriendServiceInitialized == false)
        {
            InitializeFriendsServiceAsync();
        }
        base.Open();
    }

    private void Customization()
    {
        PanelManager.Open("Customization");
    }

    private async void InitializeFriendsServiceAsync()
    {
        try
        {
            await FriendsService.Instance.InitializeAsync();
            isFriendServiceInitialized= true;
            friendsButton.interactable = true;
        }catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    private void SignOut()
    {
        ActionConfirmMenu panel = (ActionConfirmMenu)PanelManager.GetSingleton("action_confirm");
        panel.Open(SignOutResult, "Are yo sure you want to sign out?", "Yes", "No");
    }

    private void SignOutResult(ActionConfirmMenu.Result result)
    {
        if (result == ActionConfirmMenu.Result.Positive)
        {
            MenuManager.Singleton.SignOut();
            isFriendServiceInitialized = false;
        }
    }

    private void UpdatePlayerNameUI()
    {
        nameText.text = AuthenticationService.Instance.PlayerName;
    }

    private void Friends()
    {
        PanelManager.Open( "friends");
    }

    private void RenamePlayer()
    {
        GetInputMenu panel = (GetInputMenu)PanelManager.GetSingleton("input");
        panel.Open(RenamePlayerConfirm, GetInputMenu.Type.String, 20, "Enter a name for your account.", "Send", "Cancel");
    }

    private async void RenamePlayerConfirm(string input)
    {
        renameButton.interactable = false;
        try
        {
            await AuthenticationService.Instance.UpdatePlayerNameAsync(input);
            UpdatePlayerNameUI();
        }
        catch
        {
            ErrorMenu panel = (ErrorMenu)PanelManager.GetSingleton("error");
            panel.Open("Failed to change rhe account name.", "OK");
        }
        renameButton.interactable = true;
    }
}
