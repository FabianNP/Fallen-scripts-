using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class AuthenticationMenu : Panel
{
    [SerializeField] private TMP_InputField usernameInput = null; 
    [SerializeField] private TMP_InputField passwordInput = null;
    [SerializeField] private Button signinButton = null;
    [SerializeField] private Button signupButton = null;
    [SerializeField] private Button anonymouslyButton = null;

    public override void Initialize()
    {
        if (IsInitialized) return;
        anonymouslyButton.onClick.AddListener(Anonymously);
        signinButton.onClick.AddListener(SignIn);
        signupButton.onClick.AddListener(SignUp);
        base.Initialize();
    }

    public override void Open()
    {
        usernameInput.text = "";
        passwordInput.text = "";
        base.Open();
    }

    private void Anonymously()
    {
        MenuManager.Singleton.SignInAnonymouslyAsync();
    }

    private void SignIn()
    {
        string user = usernameInput.text.Trim();
        string pass = passwordInput.text.Trim();
        if(string.IsNullOrEmpty(user) == false && string.IsNullOrEmpty(pass) == false)
        {
            MenuManager.Singleton.SignInWithUsernameAndPasswordAsync(user,  pass);
        }
    }

    private void SignUp()
    {
        string user = usernameInput.text.Trim();
        string pass = passwordInput.text.Trim();
        if (string.IsNullOrEmpty(user) == false && string.IsNullOrEmpty(pass) == false)
        {
            if (IsPasswordValid(pass))
            {
                MenuManager.Singleton.SignUpWithUsernameAndPasswordAsync( user, pass);
            }
            else
            {
                ErrorMenu panel = (ErrorMenu)PanelManager.GetSingleton("error");
                panel.Open(error: "Password not match requirements. Insert at least 1 uppercase, 1 lowercase, 1 digit and 1 symbol. With min 9 characters and max 30 characters", button: "Ok");
            }
        }
    }

    private bool IsPasswordValid(string password)
    {
        if (password.Length < 8 || password.Length > 30)
        {
            return false;
        }

        bool hasUppercase = false;
        bool hasLowerCase = false;
        bool hasDigit = false;
        bool hasSymbol = false;

        foreach (char c in password) 
        {
            if (char.IsUpper(c))
            {
                hasUppercase = true;
            }
            if (char.IsLower(c))
            {
                hasLowerCase = true;
            }
            if (char.IsDigit(c))
            {
                hasDigit = true;
            }
            if (char.IsLetterOrDigit(c))
            {
                hasSymbol = true;
            }
        }
        return hasUppercase && hasLowerCase && hasDigit && hasSymbol;
    }
}
