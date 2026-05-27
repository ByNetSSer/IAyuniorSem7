using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using UnityEngine.AI;

[TaskCategory("MY_AI / Move")]
[TaskDescription("El NPC huye en dirección opuesta al enemigo. Retorna Success.")]
public class Evade : ActionVehicleNode
{
   // [Tooltip("Velocidad de evasión")]
    public float evadeSpeed = 5f;
    //[Tooltip("Distancia que busca alejarse del enemigo")]
    public float evadeDistance = 8f;

    private AIEyeNPC aIEyeNPC;
    private NavMeshAgent agent;

    public override void OnAwake()
    {
        base.OnAwake();
        aIEyeNPC = GetComponent<AIEyeNPC>();
        agent = GetComponent<NavMeshAgent>();
    }

    public override TaskStatus OnUpdate()
    {
        if (aIEyeNPC == null || aIEyeNPC.Enemy == null)
            return TaskStatus.Failure;

        // Dirección opuesta al enemigo
        Vector3 awayDir = (transform.position - aIEyeNPC.Enemy.position).normalized;
        Vector3 fleeTarget = transform.position + awayDir * evadeDistance;

        if (NavMesh.SamplePosition(fleeTarget, out NavMeshHit hit, evadeDistance, NavMesh.AllAreas))
            fleeTarget = hit.position;

        if (agent != null)
        {
            agent.speed = evadeSpeed;
            agent.SetDestination(fleeTarget);
        }
        else
        {
            transform.position = Vector3.MoveTowards(
                transform.position, fleeTarget, evadeSpeed * Time.deltaTime);
        }

        return TaskStatus.Success;
    }
}