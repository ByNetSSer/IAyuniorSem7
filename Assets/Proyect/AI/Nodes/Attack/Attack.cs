using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("MY_AI / Actions NPC")]
[TaskDescription("Ejecuta el ataque melee del NPC. Retorna Success.")]
public class Attack : ActionAttackNode
{
    public override TaskStatus OnUpdate()
    {
        ((AICharacterCombatLand)aiCharacterActions).Attack();
        return TaskStatus.Success;
    }
}