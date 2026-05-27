using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using static Readme;
[TaskCategory("MY_AI / Range")]
public class ActionRangeAttack : ActionRange  
{
    public float attackRange = 5f;
    public override void OnAwake()
    {
        base.OnAwake();
        
    }
    public override TaskStatus OnUpdate()
    {
        if (aIEyeNPC.Enemy == null)
            return TaskStatus.Failure;

        float distanceToEnemy = Vector3.Distance(transform.position, aIEyeNPC.Enemy.position);
        if (distanceToEnemy > attackRange)
            return TaskStatus.Failure;

        return TaskStatus.Success;
    }
}
