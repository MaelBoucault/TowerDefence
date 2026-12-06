using UnityEngine;
// Un groupe d'ennemis identiques : quel ennemi, combien, et le temps entre deux apparitions.
// C'est l'ancienne classe Wave du WaveManager, qui donne maintenant un EnemyData au lieu d'un prefab.
// Pas un ScriptableObject : une petite classe [System.Serializable] qu'on remplit dans l'Inspector de la vague.
[System.Serializable]
public class WaveGroup
{
    [SerializeField] private EnemyData enemy;
    [SerializeField] private int count = 5;
    [SerializeField] private float spawnInterval = 1f;
    public EnemyData GetEnemy()
    {
        return enemy;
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
// Une vague : plusieurs groupes joués l'un après l'autre.
// Exemple : 6 ennemis normaux, puis 4 rapides, puis 1 tank pour finir.
[CreateAssetMenu(fileName = "Wave", menuName = "Tower Defense/Wave Data")]
public class WaveData : ScriptableObject
{
    [SerializeField] private WaveGroup[] groups;
    public WaveGroup[] GetGroups()
    {
        return groups;
    }
}