using UnityEngine;

public class LightningCore : WeaponBase
{
    public float interval = 2f;
    float accumulator = 0f;
    public float range = 12f;
    public GameObject lightningEffectPrefab;

    protected override void Attack()
    {
        // not used
    }

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        accumulator += Time.deltaTime;
        if (accumulator >= interval / attackSpeed)
        {
            accumulator = 0;
            Strike();
        }
    }

    void Strike()
    {
        var enemies = EnemyBase.FindNearby(owner.transform.position, range);
        int strikes = Mathf.Min(4 + level, enemies.Length);
        for (int i = 0; i < strikes; i++)
        {
            var e = enemies[i];
            e.TakeDamage(damage, true);
            if (lightningEffectPrefab) Instantiate(lightningEffectPrefab, e.transform.position + Vector3.up * 1f, Quaternion.identity);
        }
    }
}
