using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    private int highScore;

    void Start()
    {
        // Load HighScore khi game bắt đầu
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        highScoreText.text = "HighScore: " + highScore;
        scoreText.text = "Score: 0";
    }

    // Tăng điểm
    public void AddScore()
    {
        score += 10;
        scoreText.text = "Score: " + score;
    }

    // Lưu HighScore
    public void SaveHighScore()
    {
        if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();

            highScoreText.text = "HighScore: " + highScore;

            Debug.Log("Saved HighScore: " + highScore);
        }
        else
        {
            Debug.Log("Không đủ để cập nhật HighScore");
        }
    }

    // Reset HighScore
    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey("HighScore");

        highScore = 0;
        highScoreText.text = "HighScore: 0";

        Debug.Log("Đã reset HighScore");
    }
}