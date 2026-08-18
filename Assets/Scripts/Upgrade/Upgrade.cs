using UnityEngine;

public enum UpgradeType
{
    IncreaseDamage,
    IncreaseAttackSpeed,
    IncreaseMovementSpeed,
    IncreaseMaxHealth,
    IncreaseXPRange,
    AddProjectiles,
    PierceProjectiles,
    ExplodeOnHit,
    OrbitCount,
    AreaDamage,
    ChanceLightning,
    ChanceFreeze,
    IncreaseDash,
    IncreasePickupRange,
    IncreaseGold,
    IncreaseHealing,
    ReduceCooldown
}

[System.Serializable]
public class Upgrade
{
    public string id;
    public string title;
    public string description;
    public UpgradeType type;
    public float value;
}
