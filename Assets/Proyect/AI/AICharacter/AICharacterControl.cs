using UnityEngine;

public class AICharacterControl : MonoBehaviour
{
    protected AIEyeNPC aIEyeNPC;
    public AIEyeNPC AIEyeNPC => aIEyeNPC;
    public virtual void LoadComponent()
    {
        aIEyeNPC =GetComponent<AIEyeNPC>();
    }
}
