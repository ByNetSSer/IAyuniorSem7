using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using static Readme;
[TaskCategory("MY_AI / Actions NPC")]
public class ActionAttackNode : ActionNode  
{
    protected AICharacterActions aiCharacterActions;
   
    public override void OnAwake()
    {
        base.OnAwake();
        aiCharacterActions = GetComponent<AICharacterActions>();
        
    }
    public override TaskStatus OnUpdate()
    {
        ((AICharacterCombatLand)aiCharacterActions).Attack();
        return TaskStatus.Success;
    }
}
