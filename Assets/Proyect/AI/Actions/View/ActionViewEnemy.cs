using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using static Readme;
[TaskCategory("MY_AI / View")]
public class ActionViewEnemy : ActionView  
{
     
    public override void OnAwake()
    {
        base.OnAwake();
        
    }
    public override TaskStatus OnUpdate()
    {
        if(aIEyeNPC.Enemy == null)
            return TaskStatus.Failure;
        return TaskStatus.Success;
    }
}
