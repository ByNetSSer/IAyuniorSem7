using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("MY_AI / Utility")]
[TaskDescription("Espera durante 'waitTime' segundos (Running). Al terminar retorna Success.")]
public class Wait : ActionNode
{
   // [Tooltip("Tiempo de espera en segundos")]
    public float waitTime = 2f;

    private float elapsedTime;

    public override void OnStart()
    {
        elapsedTime = 0f;
    }

    public override TaskStatus OnUpdate()
    {
        elapsedTime += Time.deltaTime;
        return elapsedTime >= waitTime ? TaskStatus.Success : TaskStatus.Running;
    }
}
