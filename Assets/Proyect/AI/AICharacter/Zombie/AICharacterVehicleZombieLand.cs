using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class AICharacterVehicleZombieLand :AICharacterVehicleLand  
{
     
    void Awake()
    {
        LoadComponent();
    }
    public override void LoadComponent()
    {
        base.LoadComponent();
    }
    /*
    public override void MoveTo(Vector3 position)
    {
       // base.MoveTo(position);
    }
    public override void MoveToEnemy()
    {
        base.MoveToEnemy();
         
    }
    public override void MoveToAllied()
    {
        //base.MoveToAllied();
    }
    */
}
