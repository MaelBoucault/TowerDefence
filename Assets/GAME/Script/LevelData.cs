using UnityEngine;
// Tout ce qui décrit un niveau : l'argent et les vies de départ, et la liste des vagues.
// Pour faire un niveau plus dur, on duplique l'asset et on change les chiffres : pas une ligne de code.
[CreateAssetMenu(fileName = "Level", menuName = "Tower Defense/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Départ")]
    [SerializeField] private string levelName = "Niveau 1";
    [SerializeField] private int startMoney = 150;
    [SerializeField] private int startLives = 20;
    [Header("Vagues")]
    [SerializeField] private float firstCountdown = 5f;      // temps avant la toute première vague
    [SerializeField] private float timeBetweenWaves = 10f;
    [SerializeField] private WaveData[] waves;               // dans l'ordre où elles arrivent
    public string GetLevelName()
    {
        return levelName;
    }
    public int GetStartMoney()
    {
        return startMoney;
    }
    public int GetStartLives()
    {
        return startLives;
    }
    public float GetFirstCountdown()
    {
        return firstCountdown;
    }
    public float GetTimeBetweenWaves()
    {
        return timeBetweenWaves;
    }
    public int GetWaveCount()
    {
        return waves.Length;
    }
    public WaveData GetWave(int index)
    {
        return waves[index];
    }
}