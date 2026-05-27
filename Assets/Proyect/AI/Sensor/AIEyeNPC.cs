using UnityEngine;

/// <summary>
/// Sistema de visión del NPC. Detecta enemigos y aliados por tag dentro de un rango y ángulo de visión.
/// Requiere que los enemigos tengan el tag definido en enemyTag y los aliados en alliedTag.
/// </summary>
public class AIEyeNPC : MonoBehaviour
{
    [Header("Configuración de Visión")]
    public float viewRadius = 10f;
    [Range(0f, 360f)]
    public float viewAngle = 120f;

    [Header("Tags")]
    public string enemyTag = "Enemy";
    public string alliedTag = "Allied";

    [Header("Capas para raycast (opcional)")]
    public LayerMask obstacleMask;

    // Referencia al enemigo y aliado más cercanos detectados
    public Transform Enemy;
    public Transform Allied; 

    private void Update()
    {
        DetectTargets();
    }

    private void DetectTargets()
    {
        Enemy = FindClosestInSight(enemyTag);
        Allied = FindClosestInSight(alliedTag);
    }

    /// <summary>
    /// Busca el Transform más cercano con el tag dado que esté dentro del cono de visión.
    /// </summary>
    private Transform FindClosestInSight(string tag)
    {
        GameObject[] candidates = GameObject.FindGameObjectsWithTag(tag);
        Transform closest = null;
        float closestDist = Mathf.Infinity;

        foreach (GameObject go in candidates)
        {
            // No detectarse a sí mismo si comparte tag
            if (go.transform == this.transform) continue;

            Transform t = go.transform;
            Vector3 dirToTarget = (t.position - transform.position);
            float dist = dirToTarget.magnitude;

            if (dist > viewRadius) continue;

            // Verificar ángulo de visión
            if (Vector3.Angle(transform.forward, dirToTarget.normalized) > viewAngle / 2f) continue;

            // Verificar línea de visión (si hay obstáculos configurados)
            if (obstacleMask != 0)
            {
                if (Physics.Raycast(transform.position, dirToTarget.normalized, dist, obstacleMask))
                    continue; // hay obstáculo
            }

            if (dist < closestDist)
            {
                closestDist = dist;
                closest = t;
            }
        }

        return closest;
    }

    // Dibuja el cono de visión en el editor para depuración
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 leftBound = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward;
        Vector3 rightBound = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, leftBound * viewRadius);
        Gizmos.DrawRay(transform.position, rightBound * viewRadius);

        if (Enemy != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, Enemy.position);
        }
        if (Allied != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, Allied.position);
        }
    }
}