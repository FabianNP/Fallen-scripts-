using UnityEngine;
using TMPro;
using Unity.Services.Friends;
using Unity.Services.Friends.Models;
using UnityEngine.UI;

public class FriendRequestSentItem : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI nameText = null;
    [SerializeField] private Button deleteButton = null;

    private string id = "";
    private string memberId = "";

    private void Start()
    {
        deleteButton.onClick.AddListener(DeleteFriend);
    }

    public void Initialize(Relationship relationship)
    {
        memberId = relationship.Member.Id;
        id = relationship.Id;
        nameText.text = relationship.Member.Profile.Name;
    }

    private async void DeleteFriend()
    {
        deleteButton.interactable = false;
        try
        {
            await FriendsService.Instance.DeleteOutgoingFriendRequestAsync(id);
            Destroy(gameObject);
        }
        catch
        {
            deleteButton.interactable = true;
            ErrorMenu panel = (ErrorMenu)PanelManager.GetSingleton( "error");
            panel.Open( "Failed to delete friend request.",  "OK");
        }
    }
}
