using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("MY_AI / Move")]
[TaskDescription("El NPC se mueve hacia el enemigo detectado. Retorna Success.")]
public class FollowEnemy : ActionVehicleNode
{
    public override TaskStatus OnUpdate()
    {
        if (aIEyeNPC == null || aIEyeNPC.Enemy == null)
            return TaskStatus.Failure;

        ((AICharacterVehicleLand)aiCharacterVehicle).MoveToEnemy();
        return TaskStatus.Success;
    }

    // El componente AIEyeNPC lo leemos desde ActionView. Lo cacheamos aquí.
    private AIEyeNPC aIEyeNPC;
    public override void OnAwake()
    {
        base.OnAwake();
        aIEyeNPC = GetComponent<AIEyeNPC>();
    }
}