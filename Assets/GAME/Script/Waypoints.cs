using UnityEngine;

// À mettre sur un GameObject vide "Waypoints".
// Ses ENFANTS (des GameObjects vides) sont les points de passage des ennemis, dans l'ordre.
// Le premier enfant = point d'apparition, le dernier = la base à défendre.

public class Waypoints : MonoBehaviour
{
    private Transform[] points;
        
    // On remplit le tableau une seule fois, au chargement de la scène
    private void Awake()
    {
        points = new Transform[transform.childCount];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = transform.GetChild(i);
        }
    }
    
    public Transform GetPoint(int index)
    {
        return points[index];
    }
    
    public int GetCount()
    {
        return points.Length;
    }
    
    // Dessine le chemin dans la vue Scene (pas dans le jeu)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < transform.childCount - 1; i++)
        {
            Gizmos.DrawLine(transform.GetChild(i).position, transform.GetChild(i + 1).position);
            Gizmos.DrawSphere(transform.GetChild(i).position, 0.2f);
        }
    }
}