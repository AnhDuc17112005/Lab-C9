using UnityEngine;

public class JsonManager : MonoBehaviour
{
    public void SaveJson()
    {
        PlayerData data = new PlayerData();
        data.score = 150;
        data.level = 3;

        string json = JsonUtility.ToJson(data);

        Debug.Log("JSON: " + json);
    }

    public void LoadJson()
    {
        string json = "{\"score\":150,\"level\":3}";

        PlayerData data = JsonUtility.FromJson<PlayerData>(json);

        Debug.Log("Level: " + data.level);
    }
}