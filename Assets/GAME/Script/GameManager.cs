using UnityEngine;
using UnityEngine.SceneManagement;

// Le GameManager gère l'argent, les vies, la vitesse du jeu et la fin de partie.
// Il n'y en a qu'un dans la scène : les autres scripts le reçoivent par l'Inspector.
// Les valeurs de départ viennent du niveau (un asset LevelData).
public class GameManager : MonoBehaviour
{
    // Référence à glisser dans l'Inspector (l'objet UIManager de la scène)
    [SerializeField] private UIManager uiManager;
    
    // Le niveau joué : on glisse un asset LevelData dans l'Inspector
    [SerializeField] private LevelData level;
    
    // Plus de [SerializeField] : ces valeurs sont remplies par le niveau au lancement
    private int money;
    private int lives;
    
    private bool isGameOver = false;

    private void Awake()
    {
        Time.timeScale = 1f;
        
        // On copie les valeurs de départ : l'asset, lui, ne change jamais
        money = level.GetStartMoney();
        lives = level.GetStartLives();
    }
    public LevelData GetLevel()
    {
        return level;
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
        
        uiManager.ShowEndScreen(victory);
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



