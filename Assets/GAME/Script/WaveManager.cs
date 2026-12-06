using System.Collections;
using UnityEngine;
public class WaveManager : MonoBehaviour
{
    // Références à glisser dans l'Inspector
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Waypoints waypoints;
    
    private LevelData level;         // le niveau joué, demandé au GameManager
    private float countdown;         // rempli dans Start avec le temps avant la première vague

    // private : les autres scripts ne peuvent pas modifier ces variables directement
    private int currentWave = 0;     // nombre de vagues déjà lancées
    private int enemiesAlive = 0;
    private bool isSpawning = false;
    
    private void Start()
    {
        level = gameManager.GetLevel();
        countdown = level.GetFirstCountdown();
    }
    
    public int GetWaveNumber()
    {
        return currentWave;
    }
    public int GetWaveCount()
    {
        return level.GetWaveCount();
    }
    public int GetEnemiesAlive()
    {
        return enemiesAlive;
    }
    public float GetCountdown()
    {
        return countdown;
    }
    // Appelée par Enemy quand il meurt ou arrive au bout.
    // Pas de "SetEnemiesAlive" : on ne veut pas qu'un script mette n'importe quelle valeur.
    public void EnemyRemoved()
    {
        enemiesAlive--;
    }
    private void Update()
    {
        if (gameManager.IsGameOver()) return;
        // On attend que la vague actuelle soit finie (plus d'apparition et plus d'ennemis)
        if (isSpawning || enemiesAlive > 0) return;
        // Toutes les vagues sont passées et tout le monde est mort : gagné !
        if (currentWave >= level.GetWaveCount())
        {
            gameManager.EndGame(true);
            return;
        }
        countdown -= Time.deltaTime;
        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            countdown = level.GetTimeBetweenWaves();
        }
    }
    // Bouton "Lancer la vague" : on saute le compte à rebours
    public void StartWaveNow()
    {
        countdown = 0f;
    }
    // Vrai quand on attend entre deux vagues (sert à l'UI)
    public bool IsWaiting()
    {
        return !isSpawning && enemiesAlive == 0 && currentWave < level.GetWaveCount();
    }
    // Une coroutine peut "attendre" (yield) sans bloquer le jeu
    private IEnumerator SpawnWave()
    {
        isSpawning = true;
        WaveData wave = level.GetWave(currentWave);
        currentWave++;
        
        // Une vague = plusieurs groupes, joués l'un après l'autre
        foreach (WaveGroup group in wave.GetGroups())
        {
            for (int i = 0; i < group.GetCount(); i++)
            {
                SpawnEnemy(group.GetEnemy());
                yield return new WaitForSeconds(group.GetSpawnInterval());
            }
        }

        isSpawning = false;
    }
    private void SpawnEnemy(EnemyData data)
    {
        Transform start = waypoints.GetPoint(0);
        GameObject enemyObj = Instantiate(data.GetPrefab(), start.position, start.rotation);
        // Le prefab ne connaît pas la scène : on lui donne les références dont il a besoin, et ses stats
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.Init(gameManager, this, waypoints, data);
        enemiesAlive++;
    }
}