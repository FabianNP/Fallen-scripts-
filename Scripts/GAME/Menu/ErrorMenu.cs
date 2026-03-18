using TMPro;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.UI;

public class ErrorMenu : Panel
{
    [SerializeField] private TextMeshProUGUI errorText = null;
    [SerializeField] private TextMeshProUGUI buttontext = null;
    [SerializeField] private Button actionButton = null;

    public enum Action
    {
        None = 0, StartService = 1, SignIn = 2, OpenAuthMenu = 3,
    }

    private Action action = Action.None;

    public override void Initialize()
    {
        if (IsInitialized) return;
        actionButton.onClick.AddListener(ButtonAction);
        base.Initialize();
    }

    public override void Open()
    {
        action = Action.None;
        base.Open();
    }

    public void Open(string error, string button)
    {
        Open();
        this.action = action;
        if(string.IsNullOrEmpty(error) == false)
        {
            errorText.text = error;
        }
        if (string.IsNullOrEmpty(button) == false)
        {
            errorText.text = button;
        }
    }

    private void ButtonAction()
    {
        Close();
        switch (action)
        {
            case Action.StartService:
                MenuManager.Singleton.StartClientService();
                break;
            case Action.SignIn:
                MenuManager.Singleton.SignInAnonymouslyAsync();
                break;
            case Action.OpenAuthMenu:
                PanelManager.CloseAll();
                PanelManager.Open(id: "auth");
                break;
        }
    }
}
