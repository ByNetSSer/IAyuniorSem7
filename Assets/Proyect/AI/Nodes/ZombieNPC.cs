using BehaviorDesigner.Runtime;
using UnityEngine;

[RequireComponent(typeof(BehaviorTree))]
[RequireComponent(typeof(AIEyeNPC))]
[RequireComponent(typeof(AICharacterCombatLand))]
[RequireComponent(typeof(AICharacterVehicleLand))]
public class ZombieNPC : MonoBehaviour
{
    [Header("Referencia al árbol externo del Zombie")]
    [Tooltip("Arrastra aquí el ExternalBehaviorTree del Zombie guardado como asset.")]
    public ExternalBehaviorTree zombieTree;

    private BehaviorTree bt;

    private void Start()
    {
        bt = GetComponent<BehaviorTree>();

        if (zombieTree != null)
        {
            bt.ExternalBehavior = zombieTree;
        }

        // El Zombie persigue soldados (enemigos) y no tiene aliados
        AIEyeNPC eye = GetComponent<AIEyeNPC>();
        eye.enemyTag = "Soldier"; // Los soldados son los enemigos del zombie
        eye.alliedTag = "Zombie";  // Otros zombies son aliados (no los sigue, pero los ignora)

        bt.EnableBehavior();
    }
}