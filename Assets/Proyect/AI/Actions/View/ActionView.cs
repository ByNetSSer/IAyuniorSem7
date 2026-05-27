using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using static Readme;

public class ActionView : Action
{
    protected AIEyeNPC aIEyeNPC;
    public override void OnAwake()
    {
        base.OnAwake();
        aIEyeNPC =GetComponent<AIEyeNPC>();
    }
}
