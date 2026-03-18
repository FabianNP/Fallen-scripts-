using TMPro;
using UnityEngine;
using Unity.Services.Authentication;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI playerName;
    [SerializeField] TextMeshProUGUI playerID;

    void Start()
    {
        playerID.text = AuthenticationService.Instance.PlayerId;

        playerName.text = "Player_" + Random.Range(1000,9999);
    }
}