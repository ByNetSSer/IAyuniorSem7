using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
[TaskCategory("MY_AI / Range")]
[TaskDescription("Retorna Success si hay un enemigo dentro del rango de disparo.")]
public class RangeFire : ActionRange
{
   // [Tooltip("Distancia máxima para disparar")]
    public float fireRange = 15f;

    public override TaskStatus OnUpdate()
    {
        if (aIEyeNPC.Enemy == null)
            return TaskStatus.Failure;

        float dist = Vector3.Distance(transform.position, aIEyeNPC.Enemy.position);
        return dist <= fireRange ? TaskStatus.Success : TaskStatus.Failure;
    }
}