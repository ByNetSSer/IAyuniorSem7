using UnityEngine;
using UnityEngine.AI;

public class AICharacterActionZombieLand : AICharacterCombatLand
{
    private void Awake()
    {
            LoadComponent();
    }
    public override void LoadComponent()
    {
        base.LoadComponent();
    }

    public override void Attack()
    { 
        base.Attack();
          Debug.Log("Zombie Attack!");
    } 
}
