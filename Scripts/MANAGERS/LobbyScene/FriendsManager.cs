using System.Collections.Generic;
using UnityEngine;

public class FriendsManager : MonoBehaviour
{
    public static FriendsManager Instance;

    public List<string> friends = new List<string>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        LoadFriends();
    }

    void LoadFriends()
    {
        friends.Add("Friend_1");
        friends.Add("Friend_2");
    }

    public void JoinFriend(string friendID)
    {
        //PartyManager.Instance.JoinParty(friendID);
    }
}