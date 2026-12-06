using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Le menu pause de la scène de jeu : Échap ouvre et ferme le panneau.
// Il permet aussi de revenir au menu principal.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private string menuSceneName = "MainMenu";
    
    [Header("Panneaux")]
    [SerializeField] private GameObject pausePanel;
    
    private bool isPaused = false;
    private float previousTimeScale = 1f;    // la vitesse avant la pause (x1 ou x2)
    
    private void Start()
    {
        pausePanel.SetActive(false);
    }
    
    private void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    
    // Bouton "Pause" (ou touche Échap)
    public void Pause()
    {
        // Partie finie : le temps est déjà arrêté et l'écran de fin est affiché
        if (gameManager.IsGameOver()) return;
        isPaused = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }
    
    // Bouton "Reprendre" (ou touche Échap)
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = previousTimeScale;   // on retrouve x1 ou x2
        pausePanel.SetActive(false);
    }
    
    // Bouton "Menu principal" (dans la pause et sur l'écran de fin)
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}