using UnityEngine;
using TMPro;

public class FriendItemUI : MonoBehaviour
{
    public TextMeshProUGUI friendName;

    string friendID;

    public void Setup(string id)
    {
        friendID = id;
        friendName.text = id;
    }

    public void JoinFriend()
    {
        FriendsManager.Instance.JoinFriend(friendID);
    }
}