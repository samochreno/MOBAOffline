using UnityEngine;

public enum AbilityType
{
    Skillshot,
    OnClick,
    Toggle,
    Passive,
    Ground,
    InstantCast
}

public class Ability : MonoBehaviour
{
    public AbilityType type;
    public float cooldown;
    
    public virtual void Use(GameObject player)
    {
        print("Ability was used.");
    }
}
