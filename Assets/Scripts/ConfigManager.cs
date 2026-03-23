using UnityEngine;

public class ConfigManager : MonoBehaviour
{
    public GameConfig config;

    void Start()
    {
        Debug.Log("Speed: " + config.playerSpeed);
    }
}