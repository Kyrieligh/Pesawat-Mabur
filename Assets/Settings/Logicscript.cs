using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Logicscript : MonoBehaviour
{
    public int PlayerScore ;
    public Text ScoreText;
    public GameObject gameOverScreen;

    [ContextMenu ("Add Score")]
    public void addScore(int scoreAdd)
    {
        PlayerScore = PlayerScore + scoreAdd;
        ScoreText.text = PlayerScore.ToString();
    } 

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }   

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }
}
