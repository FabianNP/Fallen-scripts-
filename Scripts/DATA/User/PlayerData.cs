using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public string playerName;
    public int score;
}

public class SaveLoadManager : MonoBehaviour
{
    void SaveData()
    {
        PlayerData player = new PlayerData { playerName = "John", score = 100 };
        string json = JsonUtility.ToJson(player);
        PlayerPrefs.SetString("SaveData", json);
        PlayerPrefs.Save();
        Debug.Log("Datos guardados: " + json);// enviado al server
    }

    void LoadData()
    {
        string json = PlayerPrefs.GetString("SaveData", "{}");
        PlayerData loadedPlayer = JsonUtility.FromJson<PlayerData>(json);
        Debug.Log("Datos cargados: " + loadedPlayer.playerName + ", Score: " + loadedPlayer.score);// llamado al server
    }
}
