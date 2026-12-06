using UnityEngine;
using UnityEngine.SceneManagement;
// Le menu principal : Jouer et Quitter.
// À mettre sur un objet vide MainMenu, dans la scène du même nom. Les boutons appellent ces fonctions avec leur OnClick.
public class MainMenu : MonoBehaviour
{
    // Le nom de la scène du jeu. Elle doit être dans File > Build Profiles > Scene List !
    [SerializeField] private string gameSceneName = "Level_01_Plains";
    private void Start()
    {
        // On peut arriver ici depuis une partie en pause : on relance le temps
        Time.timeScale = 1f;
    }
    // Bouton "Jouer"
    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    // Bouton "Quitter"
    public void Quit()
    {
        // Application.Quit ferme le jeu... mais ne fait rien dans l'éditeur.
        // #if UNITY_EDITOR : ces lignes ne sont compilées que dans l'éditeur, pas dans le jeu final.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}