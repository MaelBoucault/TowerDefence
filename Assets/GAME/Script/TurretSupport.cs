using UnityEngine;

// À mettre sur les cubes où l'on peut poser une tourelle.
// Le cube a besoin d'un Collider (pour être cliqué) et d'un Renderer (pour changer de couleur).
public class TurretSupport : MonoBehaviour
{
    [SerializeField] private Color hoverColor = Color.yellow;
    [SerializeField] private Color occupiedColor = Color.red;

    private GameObject turret;   // la tourelle posée dessus (null si libre)
    private Renderer rend;
    private Color baseColor;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    public bool HasTurret()
    {
        return turret != null;
    }

    public void Hover()
    {
        if (turret == null)
        {
            rend.material.color = hoverColor;
        }
        else
        {
            rend.material.color = occupiedColor;
        }
    }

    public void StopHover()
    {
        rend.material.color = baseColor;
    }

    public void BuildTurret(TurretData data)
    {
        // On pose la tourelle sur le dessus du cube
        Vector3 position = transform.position + Vector3.up * (transform.localScale.y / 2f);
        turret = Instantiate(data.GetPrefab(), position, Quaternion.identity);

        // Donne ses données à la tourelle : sans ça, elle ne tire pas
        Turret turretScript = turret.GetComponent<Turret>();
        if (turretScript != null)
        {
            turretScript.Init(data);
        }
        else
        {
            Debug.LogWarning("Le prefab " + data.GetPrefab().name + " n'a pas de script Turret !");
        }
    }
}