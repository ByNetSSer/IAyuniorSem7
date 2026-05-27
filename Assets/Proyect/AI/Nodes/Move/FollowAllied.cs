using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using UnityEngine.AI;

[TaskCategory("MY_AI / Move")]
[TaskDescription("El NPC se mueve hacia el aliado detectado. Retorna Success.")]
public class FollowAllied : ActionVehicleNode
{
    //[Tooltip("Velocidad de seguimiento")]
    public float moveSpeed = 3.5f;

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
        if (aIEyeNPC == null || aIEyeNPC.Allied == null)
            return TaskStatus.Failure;

        Transform alliedTarget = aIEyeNPC.Allied;

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.SetDestination(alliedTarget.position);
        }
        else
        {
            transform.position = Vector3.MoveTowards(
                transform.position, alliedTarget.position, moveSpeed * Time.deltaTime);
            Vector3 dir = (alliedTarget.position - transform.position).normalized;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(dir);
        }

        return TaskStatus.Success;
    }
}