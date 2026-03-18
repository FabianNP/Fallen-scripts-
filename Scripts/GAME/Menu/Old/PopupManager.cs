using UnityEngine;
using UnityEngine.UI;

public class PopupManager : MonoBehaviour
{
    public CharacterDatabase characterDatabase;
    public Button playerOneBtn;
    public Button playerTwoBtn;
    public Button closePopup;
    public GameObject popupPanel; // Assign the PopupPanel in the Inspector

    private int characterIndex;

    private void Awake()  
    {
        playerOneBtn.onClick.AddListener(() => { setCharacterIndex(0); });
        playerTwoBtn.onClick.AddListener(() => { setCharacterIndex(1); });
        closePopup.onClick.AddListener(HidePopup);
    }
    void Start()
    {
        popupPanel.SetActive(false); // Hide popup at the start
    }

    void OnDestroy()
    {
        closePopup.onClick.RemoveListener(HidePopup);
    }

    public void ShowPopup()
    {
        popupPanel.SetActive(true); // Show the popup
    }

    public void HidePopup()
    {
        popupPanel.SetActive(false); // Hide the popup
    }

    private void setCharacterIndex(int index)
    {
        characterIndex = index;
        
    }
}
