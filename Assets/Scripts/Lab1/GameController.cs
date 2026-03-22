using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.score += 10;
        Debug.Log("Name: " + GameData.playerName);
        Debug.Log("Score: " + GameManager.Instance.score);
    }

    public void LoadScene()
    {
        SceneManager.LoadScene("Menu");
    }
}