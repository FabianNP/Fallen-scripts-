using UnityEngine;
using TMPro;

public class PartyPlayerUI : MonoBehaviour
{
    public TextMeshProUGUI playerName;

    public void Setup(string name)
    {
        playerName.text = name;
    }
}