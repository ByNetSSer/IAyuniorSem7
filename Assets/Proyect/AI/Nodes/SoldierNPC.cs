using BehaviorDesigner.Runtime;
using UnityEngine;

[RequireComponent(typeof(BehaviorTree))]
[RequireComponent(typeof(AIEyeNPC))]
[RequireComponent(typeof(AICharacterCombatLand))]
[RequireComponent(typeof(AICharacterVehicleLand))]
public class SoldierNPC : MonoBehaviour
{
    [Header("Referencia al árbol externo del Soldado")]
    [Tooltip("Arrastra aquí el ExternalBehaviorTree del Soldado guardado como asset.")]
    public ExternalBehaviorTree soldierTree;

    private BehaviorTree bt;

    private void Start()
    {
        bt = GetComponent<BehaviorTree>();

        if (soldierTree != null)
        {
            bt.ExternalBehavior = soldierTree;
        }

        // Configurar tags del ojo
        AIEyeNPC eye = GetComponent<AIEyeNPC>();
        eye.enemyTag = "Zombie";   // Los zombies son enemigos del soldado
        eye.alliedTag = "Soldier";  // Otros soldados son aliados

        bt.EnableBehavior();
    }
}