using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using static Readme;
[TaskCategory("MY_AI / Move")]
public class ActionFollowEnemy : ActionVehicleNode
{
     
    public override void OnAwake()
    {
        base.OnAwake();
         
    }
    public override TaskStatus OnUpdate()
    {
         
        ((AICharacterVehicleLand)aiCharacterVehicle).MoveToEnemy();
        return TaskStatus.Success;
    }

}
