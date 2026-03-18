using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Services.Authentication;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private IEnumerator Start()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            yield break;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        yield return new WaitUntil(() => ServicesManager.Instance.IsInitialized);

        DecideNextScene();
    }

    void DecideNextScene()
    {
        if (AuthenticationService.Instance.IsSignedIn)
        {
            SceneManager.LoadScene("2_Lobby");
        }
        else
        {
            SceneManager.LoadScene("1_Auth");
        }
    }
}