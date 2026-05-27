using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using static Readme;

public class ActionVehicleNode :ActionNode  
{
     
    protected AICharacterVehicle aiCharacterVehicle;
    public override void OnAwake()
    {
        base.OnAwake();
        
        aiCharacterVehicle = GetComponent<AICharacterVehicle>();
    }
}
