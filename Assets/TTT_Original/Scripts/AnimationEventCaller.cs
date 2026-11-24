using UnityEngine;

public class AnimationEventCaller : MonoBehaviour
{
    private Enemy targetChara;

    public void CallAttack()
    {
        if (targetChara == null)
            targetChara = GetComponentInParent<Enemy>();
        if (targetChara != null)
        {
            Debug.Log("CallAttack works");
            targetChara.PerformActualAttack();
        }
    }
}
