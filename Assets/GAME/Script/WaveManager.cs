using System.Collections;
using UnityEngine;
// Une vague = quel ennemi, combien, et le temps entre deux apparitions.
// [System.Serializable] permet de la remplir dans l'Inspector.
[System.Serializable]
public class Wave
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int count = 5;
    [SerializeField] private float spawnInterval = 1f;
    public GameObject GetEnemyPrefab()
    {
        return enemyPrefab;
    }
    public int GetCount()
    {
        return count;
    }
    public float GetSpawnInterval()
    {
        return spawnInterval;
    }
}
// Le WaveManager gère le compte à rebours entre les vagues et fait apparaître les ennemis.
public class WaveManager : MonoBehaviour
{
    // Références à glisser dans l'Inspector
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Waypoints waypoints;
    [SerializeField] private Wave[] waves;
    [SerializeField] private float timeBetweenWaves = 10f;
    [SerializeField] private float countdown = 5f;   // temps avant la toute première vague
    // private : les autres scripts ne peuvent pas modifier ces variables directement
    private int currentWave = 0;     // nombre de vagues déjà lancées
    private int enemiesAlive = 0;
    private bool isSpawning = false;
    // Getters : les autres scripts peuvent LIRE les valeurs
    public int GetWaveNumber()
    {
        return currentWave;
    }
    public int GetWaveCount()
    {
        return waves.Length;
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
        if (currentWave >= waves.Length)
        {
            gameManager.EndGame(true);
            return;
        }
        countdown -= Time.deltaTime;
        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            countdown = timeBetweenWaves;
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
        return !isSpawning && enemiesAlive == 0 && currentWave < waves.Length;
    }
    // Une coroutine peut "attendre" (yield) sans bloquer le jeu
    private IEnumerator SpawnWave()
    {
        isSpawning = true;
        Wave wave = waves[currentWave];
        currentWave++;
        for (int i = 0; i < wave.GetCount(); i++)
        {
            SpawnEnemy(wave.GetEnemyPrefab());
            yield return new WaitForSeconds(wave.GetSpawnInterval());
        }
        isSpawning = false;
    }
    private void SpawnEnemy(GameObject prefab)
    {
        Transform start = waypoints.GetPoint(0);
        GameObject enemyObj = Instantiate(prefab, start.position, start.rotation);
        // Le prefab ne connaît pas la scène : on lui donne les références dont il a besoin
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.Init(gameManager, this, waypoints);
        enemiesAlive++;
    }
}