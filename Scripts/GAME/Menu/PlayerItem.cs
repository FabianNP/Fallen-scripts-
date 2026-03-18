using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerItem : MonoBehaviour
{
    [SerializeField] private Button selectButton = null;
   private void Start()
   {
        selectButton.onClick.AddListener(Clicked);
   }
    
    private void Clicked()
    {
        PlayerProfileMenu panel = (PlayerProfileMenu)PanelManager.GetSingleton( "player_profile");
        panel.Open("1", "Fab");
    }
}
