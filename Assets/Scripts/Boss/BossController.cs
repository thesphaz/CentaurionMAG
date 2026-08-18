using UnityEngine;

public class BossController : MonoBehaviour
{
    public float maxHealth = 1000f;
    public float health;
    public float phaseThreshold = 0.5f;
    public GameObject bossBarUI; // assign

    void OnEnable()
    {
        health = maxHealth;
        // show bar UI
    }

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        // boss AI rudimentary: rotate and shoot or charge
    }

    public void TakeDamage(float d)
    {
        health -= d;
        // update bar
        if (health <= 0) Die();
    }

    void Die()
    {
        // reward huge XP & upgrades
        XPOrb.Spawn(transform.position, 150);
        gameObject.SetActive(false);
        // notify Stats
        StatsManager.BossDefeated();
    }
}
