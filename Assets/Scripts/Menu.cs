using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void StartGame()
    {
        GameData.score = 999; // truyền dữ liệu
        SceneManager.LoadScene("Game");
    }
}