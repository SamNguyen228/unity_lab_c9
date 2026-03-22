using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    private string path;

    private void Awake()
    {
        // Đường dẫn lưu file
        path = Application.persistentDataPath + "/save.json";

        Debug.Log("Save Path: " + path);
    }

    // SAVE
    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.level = 1;
        data.score = 100;
        data.timePlayed = 50.5f;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(path, json);

        Debug.Log("Game Saved!");
    }

    // LOAD
    public void LoadGame()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            SaveData data = JsonUtility.FromJson<SaveData>(json);

            Debug.Log("Level: " + data.level);
            Debug.Log("Score: " + data.score);
            Debug.Log("Time: " + data.timePlayed);
        }
        else
        {
            Debug.Log("No Save File!");
        }
    }
}