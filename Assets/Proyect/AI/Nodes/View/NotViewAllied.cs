using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("MY_AI / View")]
[TaskDescription("Retorna Success si el NPC NO detecta ningún aliado. Failure si hay uno visible.")]
public class NotViewAllied : ActionView
{
    public override TaskStatus OnUpdate()
    {
        return aIEyeNPC.Allied == null ? TaskStatus.Success : TaskStatus.Failure;
    }
}