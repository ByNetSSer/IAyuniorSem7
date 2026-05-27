using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("MY_AI / View")]
[TaskDescription("Retorna Success si el NPC detecta un aliado. Failure si no hay aliado a la vista.")]
public class ViewAllied : ActionView
{
    public override TaskStatus OnUpdate()
    {
        return aIEyeNPC.Allied != null ? TaskStatus.Success : TaskStatus.Failure;
    }
}