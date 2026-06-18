using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{

    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;
    private int collisionCount = 0;
    private int maxCollisions = 5;
    private float collisionCooldown = 1f; 
    private float lastCollisionTime = -1f;

    [ContextMenu("Add Score")]
    public void addScore(int scoreToAdd)
    {
        playerScore = playerScore + scoreToAdd;
        scoreText.text = playerScore.ToString();

       
        if (playerScore <= 0)
        {
            gameOver();
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }

    public void addCollision()
    {

        if (collisionCount >= maxCollisions)
        {
            return;
        }


        if (Time.time - lastCollisionTime < collisionCooldown)
        {
            return;
        }

        collisionCount++;
        lastCollisionTime = Time.time;
        

        if (collisionCount >= maxCollisions)
        {
            gameOver();
        }
    }

    public bool isGameOver()
    {
        return collisionCount >= maxCollisions;
    }
   
}
