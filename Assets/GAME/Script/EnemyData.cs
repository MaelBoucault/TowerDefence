using UnityEngine;

// Les données d'un type d'ennemi : ce qu'il EST (ses stats), pas ce qu'il FAIT.
// Le comportement (avancer, prendre des dégâts) reste dans le script Enemy.
// Un ScriptableObject est un fichier de données rangé dans le projet, comme un matériau :
// on en crée un par type d'ennemi (normal, rapide, tank...) sans écrire de code.
// [CreateAssetMenu] ajoute l'entrée dans la fenêtre Project : clic droit > Create > Tower Defense > Enemy Data.


[CreateAssetMenu(fileName = "EnemyData", menuName = "Tower Defense/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Apparence")]
    [SerializeField] private string enemyName = "Ennemi";
    [SerializeField] private GameObject prefab;     // le modèle à faire apparaître (il porte le script Enemy)
    [Header("Stats")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private int reward = 10;       // argent gagné quand on le tue
    [SerializeField] private int damage = 1;        // vies perdues s'il arrive au bout
    // Que des getters : en jeu, personne ne doit modifier l'asset.
    // (Une modification faite pendant le Play resterait enregistrée dans le fichier !)
    public string GetEnemyName()
    {
        return enemyName;
    }
    public GameObject GetPrefab()
    {
        return prefab;
    }
    public float GetSpeed()
    {
        return speed;
    }
    public int GetMaxHealth()
    {
        return maxHealth;
    }
    public int GetReward()
    {
        return reward;
    }
    public int GetDamage()
    {
        return damage;
    }
}