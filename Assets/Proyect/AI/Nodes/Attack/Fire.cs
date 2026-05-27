using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("MY_AI / Actions NPC")]
[TaskDescription("El NPC dispara al enemigo. Retorna Success.")]
public class Fire : ActionAttackNode
{
    public override TaskStatus OnUpdate()
    {
        ((AICharacterCombatLand)aiCharacterActions).Fire();
        return TaskStatus.Success;
    }
}