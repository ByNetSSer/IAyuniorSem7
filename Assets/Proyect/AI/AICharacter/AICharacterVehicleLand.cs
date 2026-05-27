using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Componente de movimiento del NPC en tierra.
/// Usa NavMeshAgent. Agrega este script al mismo GameObject que el BehaviorTree.
/// </summary>
public class AICharacterVehicleLand : AICharacterVehicle
{
    [Header("Movimiento")]
    public float moveSpeed = 3.5f;
    [Tooltip("Distancia mínima al destino para considerar que llegó")]
    public float stoppingDistance = 1.5f;

    private NavMeshAgent agent;
    private AIEyeNPC eye;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        eye = GetComponent<AIEyeNPC>();

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = stoppingDistance;
        }
    }

    /// <summary>
    /// Mueve el NPC hacia el enemigo detectado por AIEyeNPC.
    /// Llamado por el nodo FollowEnemy.
    /// </summary>
    public virtual void MoveToEnemy()
    {
        if (eye == null || eye.Enemy == null) return;

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.SetDestination(eye.Enemy.position);
        }
        else
        {
            // Fallback sin NavMeshAgent
            Vector3 dir = (eye.Enemy.position - transform.position).normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}