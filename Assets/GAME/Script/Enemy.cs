using UnityEngine;

// Un ennemi suit les points du chemin (Waypoints) les uns après les autres.
// Il a besoin d'un Collider pour que les tourelles le détectent (Physics.OverlapSphere).
// C'est un prefab : il ne peut pas avoir de références vers la scène dans l'Inspector,
// c'est le WaveManager qui les lui donne avec Init() quand il le crée.
// Ses stats ne sont plus écrites ici : elles viennent d'un asset EnemyData.


public class Enemy : MonoBehaviour
{
    private EnemyData data;
    private int health;
    
    
    private GameManager gameManager;
    private WaveManager waveManager;
    private Waypoints waypoints;
    
    private int waypointIndex = 0;              // le point du chemin vers lequel on se dirige
    private bool isDead = false;
    
    // Appelée par le WaveManager juste après avoir créé l'ennemi
    public void Init(GameManager newGameManager, WaveManager newWaveManager, Waypoints newWaypoints, EnemyData newData)
    {
        gameManager = newGameManager;
        waveManager = newWaveManager;
        waypoints = newWaypoints;
        
        data = newData;
        health = data.GetMaxHealth();
    }
    
    private void Update()
    {
        Transform target = waypoints.GetPoint(waypointIndex);
        
        // On avance vers le point
        transform.position = Vector3.MoveTowards(transform.position, target.position, data.GetSpeed() * Time.deltaTime);
        transform.LookAt(target.position);
        
        // Arrivé au point ? On passe au suivant
        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            waypointIndex++;
            if (waypointIndex >= waypoints.GetCount())
            {
                ReachEnd();
            }
        }
    }
    
    // Appelée par un projectile (ou une tourelle) qui touche l'ennemi
    public void TakeDamage(int amount)
    {
        // Déjà mort : on ignore les tirs suivants (sinon on gagnerait la récompense deux fois)
        if (isDead) return;
        health -= amount;
        if (health <= 0)
        {
            health = 0;
            Die();
        }
    }
    
    private void Die()
    {
        isDead = true;
        gameManager.AddMoney(data.GetReward());
        waveManager.EnemyRemoved();
        Destroy(gameObject);
    }
    
    private void ReachEnd()
    {
        isDead = true;
        gameManager.LoseLife(data.GetDamage());
        waveManager.EnemyRemoved();
        Destroy(gameObject);
    }
}