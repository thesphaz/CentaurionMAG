using UnityEngine;

public class Shockwave : WeaponBase
{
    public float cooldown = 3f;
    float acc = 0f;
    public float radius = 5f;

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        acc += Time.deltaTime;
        if (acc >= cooldown / attackSpeed)
        {
            acc = 0;
            Emit();
        }
    }

    void Emit()
    {
        var nearby = EnemyBase.FindNearby(owner.transform.position, radius);
        foreach (var e in nearby)
        {
            e.TakeDamage(damage);
            // small knockback
            var dir = (e.transform.position - owner.transform.position).normalized;
            e.ApplyImpulse(dir * 4f);
        }
    }

    protected override void Attack() { }
}
