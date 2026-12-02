using UnityEngine;

public abstract class SkillSO : ScriptableObject
{
    [Header("Skill Properties")]
    public string skillName;
    public int energyCost;
    public float duration;
    public Sprite icon;

    public abstract bool Activate(Player player);

    public virtual bool CanActivate(Player player)
    {
        return player != null;
    }
}
