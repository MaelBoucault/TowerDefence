using UnityEngine;
using UnityEngine.SceneManagement;

// Le GameManager gère l'argent, les vies, la vitesse du jeu et la fin de partie.
// Il n'y en a qu'un dans la scène : les autres scripts le reçoivent par l'Inspector.

public class GameManager : MonoBehaviour
{
    [Header("Économie")]
    [SerializeField] private int money = 150;
    
    [Header("Vies")]
    [SerializeField] private int lives = 20;
    
    
    private bool isGameOver = false;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    public int GetMoney()
    {
        return money;
    }
    
    public int GetLives()
    {
        return lives;
    }
    
    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool Spend(int cost)
    {
        if (money < cost)
        {
            return false;
        }
        
        money -= cost;
        return true;
    }

    public void AddMoney(int amount)
    {
        money += amount;
    }
    
    public void LoseLife(int amount)
    {
        if (isGameOver) return;
        
        lives -= amount;
        if (lives <= 0)
        {
            lives = 0;
            EndGame(false);
        }
    }
    
    public void EndGame(bool victory)
    {
        if (isGameOver) return;
        
        isGameOver = true;
        Time.timeScale = 0f;
        
        Debug.Log("Fin de la parties. Victoire : " + victory);
    
    }

    public void TooggleSpeed()
    {
        if (isGameOver) return;

        if (Time.timeScale == 1f)
        {
            Time.timeScale = 2f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }
    
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}



