using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
[TaskCategory("MY_AI / Range")]
[TaskDescription("Retorna Success si hay un enemigo dentro del rango de ataque melee.")]
public class RangeAttack : ActionRange
{
    //[Tooltip("Distancia máxima para ataque cuerpo a cuerpo")]
    public float attackRange = 2f;

    public override TaskStatus OnUpdate()
    {
        if (aIEyeNPC.Enemy == null)
            return TaskStatus.Failure;

        float dist = Vector3.Distance(transform.position, aIEyeNPC.Enemy.position);
        return dist <= attackRange ? TaskStatus.Success : TaskStatus.Failure;
    }
}