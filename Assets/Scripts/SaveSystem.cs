using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
    string path;

    void Start()
    {
        path = Application.persistentDataPath + "/save.json";
        Debug.Log("Path: " + path);
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.level = 2;
        data.score = 999;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(path, json);

        Debug.Log("Đã lưu file");
    }

    public void LoadGame()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            SaveData data = JsonUtility.FromJson<SaveData>(json);

            Debug.Log("Level: " + data.level);
            Debug.Log("Score: " + data.score);
        }
        else
        {
            Debug.Log("Chưa có file save");
        }
    }
}