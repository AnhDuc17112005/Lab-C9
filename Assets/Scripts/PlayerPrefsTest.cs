using UnityEngine;

public class PlayerPrefsTest : MonoBehaviour
{
    void Start()
    {
        // Save
        PlayerPrefs.SetInt("HighScore", 500);
        PlayerPrefs.Save();

        // Load
        int score = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log("HighScore: " + score);
    }
}