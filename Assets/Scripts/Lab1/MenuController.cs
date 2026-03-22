using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        GameData.playerName = "Sam";
        GameData.score = 0;

        SceneManager.LoadScene("Game");
    }
}