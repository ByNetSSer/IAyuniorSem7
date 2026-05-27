using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("MY_AI / View")]
[TaskDescription("Retorna Success si el NPC NO detecta ningún enemigo. Failure si hay uno visible.")]
public class NotViewEnemy : ActionView
{
    public override TaskStatus OnUpdate()
    {
        return aIEyeNPC.Enemy == null ? TaskStatus.Success : TaskStatus.Failure;
    }
}
