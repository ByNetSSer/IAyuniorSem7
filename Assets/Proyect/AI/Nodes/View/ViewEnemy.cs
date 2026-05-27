using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("MY_AI / View")]
[TaskDescription("Retorna Success si el NPC detecta un enemigo. Failure si no hay enemigo a la vista.")]
public class ViewEnemy : ActionView
{
    public override TaskStatus OnUpdate()
    {
        return aIEyeNPC.Enemy != null ? TaskStatus.Success : TaskStatus.Failure;
    }
}
