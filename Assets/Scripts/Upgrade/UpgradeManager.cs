using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager I;
    void Awake() { I = this; }

    public void ApplyUpgrade(Upgrade u)
    {
        // For demo, apply to player stats and weapons
        var p = FindObjectOfType<PlayerController>();
        if (p == null) return;
        switch (u.type)
        {
            case UpgradeType.IncreaseDamage:
                foreach (var w in p.weapons) w.damage += u.value;
                break;
            case UpgradeType.IncreaseAttackSpeed:
                foreach (var w in p.weapons) w.attackSpeed += u.value;
                break;
            case UpgradeType.IncreaseMovementSpeed:
                p.moveSpeed += u.value;
                break;
            case UpgradeType.IncreaseMaxHealth:
                p.maxHealth += u.value;
                p.health += u.value;
                break;
            case UpgradeType.IncreaseXPRange:
                p.xpRange += u.value;
                break;
            case UpgradeType.AddProjectiles:
                foreach (var w in p.weapons)
                    if (w is RapidBlaster rb) rb.projectilesPerShot += Mathf.RoundToInt(u.value);
                break;
            case UpgradeType.PierceProjectiles:
                foreach (var w in p.weapons)
                    if (w is RapidBlaster || w is VoidOrb)
                    {
                        // set projectile prefabs to pierce where possible (simplified)
                    }
                break;
            default:
                Debug.Log("Applied upgrade: " + u.title);
                break;
        }
    }
}
