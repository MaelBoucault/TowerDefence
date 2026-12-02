
using UnityEngine;
using UnityEngine.Pool;

// La tourelle cherche les ennemis autour d'elle avec Physics.OverlapSphere :
// à chaque image, on demande à Unity tous les colliders dans une sphère invisible
// de rayon "range". Si l'un d'eux est un ennemi, on le vise et on lui tire dessus.

public class Turret : MonoBehaviour
{
    [Header("Boutique")]
    [SerializeField] private string turretName = "Tourelle";
    [SerializeField] private int cost = 50;
    
    [Header("Tir")]
    [SerializeField] private float range = 5f;
    [SerializeField] private float fireRate = 2f;   // tirs par seconde
    [SerializeField] private int damage = 2;
    [SerializeField] private GameObject projectilePrefab;
    
    [Header("Rotation")]
    [SerializeField] private Transform head;            // la partie qui tourne (l'enfant "Head")
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float angleOffset = 0f;    // si le canon ne vise pas dans le bon sens : essayer 90, 180 ou -90
    
    private Enemy target;
    private float fireCountdown = 0f;
    
    private ObjectPool<Projectile> pool;
    
    public string GetName()
    {
        return turretName;
    }
    
    public int GetCost()
    {
        return cost;
    }
    
    private void Awake()
    {
        if (projectilePrefab == null) return;

        pool = new ObjectPool<Projectile>(
            createFunc: CreateProjectile,
            actionOnGet: p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => Destroy(p.gameObject),
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
        );
    }
    
    private Projectile CreateProjectile()
    {
        GameObject obj = Instantiate(projectilePrefab);
        Projectile projectile = obj.GetComponent<Projectile>();
        projectile.SetPool(pool);
        return projectile;
    }
    
    private void Update()
    {
        FindTarget();
        // Pas d'ennemi à portée : rien à faire
        if (target == null) return;
        Aim();
        fireCountdown -= Time.deltaTime;
        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }
    }
    
    private void FindTarget()
    {
        target = null;
        // Tous les colliders dans la sphère de portée
        Collider[] colliders = Physics.OverlapSphere(transform.position, range);
        foreach (Collider col in colliders)
        {
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                target = enemy;
                return; // on a trouvé un ennemi, on arrête de chercher
            }
        }
    }
    
    private void Aim()
    {
        if (head == null) return;
        Vector3 direction = target.transform.position - head.position;
        direction.y = 0f; // la tête tourne seulement à l'horizontale
        Quaternion targetRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, angleOffset, 0f);
        head.rotation = Quaternion.Slerp(head.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }
    
    private void Shoot()
    {
        // Sans projectile : dégâts directs
        if (projectilePrefab == null)
        {
            target.TakeDamage(damage);
            return;
        }
        Vector3 start = transform.position + Vector3.up;
        if (head != null)
        {
            start = head.position;
        }
        Projectile projectile = pool.Get();
        projectile.transform.position = start;
        projectile.Init(target, damage);
    }
    
    // Affiche la portée quand la tourelle est sélectionnée dans la vue Scene
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}