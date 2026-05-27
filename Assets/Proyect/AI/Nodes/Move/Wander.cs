using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using UnityEngine.AI;

[TaskCategory("MY_AI / Move")]
[TaskDescription("El NPC patrulla eligiendo destinos aleatorios. Siempre retorna Success.")]
public class Wander : ActionVehicleNode
{
   // [Tooltip("Radio máximo del área de patrullaje")]
    public float wanderRadius = 10f;
   // [Tooltip("Distancia mínima al destino para elegir uno nuevo")]
    public float arrivalThreshold = 1f;
   // [Tooltip("Velocidad de movimiento")]
    public float moveSpeed = 3f;

    private NavMeshAgent agent;
    private Vector3 currentDestination;
    private bool hasDestination = false;

    public override void OnAwake()
    {
        base.OnAwake();
        agent = GetComponent<NavMeshAgent>();
    }

    public override void OnStart()
    {
        PickNewDestination();
    }

    public override TaskStatus OnUpdate()
    {
        if (!hasDestination || Vector3.Distance(transform.position, currentDestination) < arrivalThreshold)
        {
            PickNewDestination();
        }

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.SetDestination(currentDestination);
        }
        else
        {
            // Fallback sin NavMeshAgent
            transform.position = Vector3.MoveTowards(
                transform.position, currentDestination, moveSpeed * Time.deltaTime);
        }

        return TaskStatus.Success;
    }

    private void PickNewDestination()
    {
        Vector2 rand2D = Random.insideUnitCircle * wanderRadius;
        Vector3 candidate = transform.position + new Vector3(rand2D.x, 0, rand2D.y);

        // Intentar conseguir un punto válido en la NavMesh
        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
            currentDestination = hit.position;
        else
            currentDestination = candidate;

        hasDestination = true;
    }
}