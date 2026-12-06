using UnityEngine;
using UnityEngine.Pool;

// Portée, cadence, dégâts et projectile viennent d'un asset TurretData, donné par Init().
public class Turret : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private Transform head;            // la partie qui tourne (l'enfant "Head")
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float angleOffset = 0f;    // si le canon ne vise pas dans le bon sens : essayer 90, 180 ou -90

    private TurretData data;
    private Enemy target;
    private float fireCountdown = 0f;
    private ObjectPool<Projectile> pool;

    // Appelée par le support juste après avoir posé la tourelle
    public void Init(TurretData newData)
    {
        data = newData;

        // Pas de projectile (dégâts directs) : pas besoin de pool
        if (data.GetProjectilePrefab() == null) return;

        pool = new ObjectPool<Projectile>(
            CreateProjectile,
            p => p.gameObject.SetActive(true),
            p => p.gameObject.SetActive(false),
            p => Destroy(p.gameObject));
    }

    private Projectile CreateProjectile()
    {
        GameObject obj = Instantiate(data.GetProjectilePrefab());
        Projectile projectile = obj.GetComponent<Projectile>();
        projectile.SetPool(pool);
        return projectile;
    }

    private void Update()
    {
        // Tourelle posée à la main dans la scène, sans Init : elle ne sait pas tirer
        if (data == null) return;

        FindTarget();

        // Pas d'ennemi à portée : rien à faire
        if (target == null) return;

        Aim();

        fireCountdown -= Time.deltaTime;
        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / data.GetFireRate();
        }
    }

    private void FindTarget()
    {
        target = null;

        // Tous les colliders dans la sphère de portée
        Collider[] colliders = Physics.OverlapSphere(transform.position, data.GetRange());
        foreach (Collider col in colliders)
        {
            Enemy enemy = col.GetComponentInParent<Enemy>();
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
        if (direction == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, angleOffset, 0f);
        head.rotation = Quaternion.Slerp(head.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    private void Shoot()
    {
        // Sans projectile : dégâts directs
        if (pool == null)
        {
            target.TakeDamage(data.GetDamage());
            return;
        }

        Vector3 start = head != null ? head.position : transform.position + Vector3.up;

        Projectile projectile = pool.Get();
        projectile.transform.position = start;
        projectile.Init(target, data.GetDamage());
    }

    // Affiche la portée quand la tourelle est sélectionnée dans la vue Scene
    private void OnDrawGizmosSelected()
    {
        // Dans l'éditeur, hors Play, la tourelle n'a pas encore reçu ses données
        if (data == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, data.GetRange());
    }
}