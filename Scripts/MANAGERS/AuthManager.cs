using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AuthManager : MonoBehaviour
{
    public async void LoginAsGuest()
    {
        await ServicesManager.Instance.SignInAnonymously();

        SceneManager.LoadScene("2_Lobby");
    }
}