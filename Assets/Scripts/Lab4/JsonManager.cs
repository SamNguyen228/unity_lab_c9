using UnityEngine;

public class JsonManager : MonoBehaviour
{
    void Start()
    {
        SaveData();
        LoadData();
    }

    void SaveData()
    {
        // 1. Tạo object
        PlayerData data = new PlayerData();
        data.playerName = "Sam";
        data.score = 100;
        data.level = 2;

        // 2. Convert sang JSON
        string json = JsonUtility.ToJson(data, true);

        Debug.Log("JSON:\n" + json);

        // Lưu tạm vào biến
        PlayerPrefs.SetString("PlayerData", json);
    }

    void LoadData()
    {
        // 1. Lấy JSON
        string json = PlayerPrefs.GetString("PlayerData", "");

        // 2. Convert ngược
        PlayerData data = JsonUtility.FromJson<PlayerData>(json);

        // 3. In ra
        Debug.Log("Loaded Name: " + data.playerName);
        Debug.Log("Loaded Score: " + data.score);
        Debug.Log("Loaded Level: " + data.level);
    }
}