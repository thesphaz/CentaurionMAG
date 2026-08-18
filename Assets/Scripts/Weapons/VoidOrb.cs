using UnityEngine;

public class VoidOrb : WeaponBase
{
    public GameObject orbPrefab;
    public float speed = 6f;

    protected override void Attack()
    {
        var enemies = EnemyBase.FindNearby(owner.transform.position, 15f);
        Vector3 dir = enemies.Length > 0 ? (enemies[0].transform.position - transform.position).normalized : transform.forward;
        var go = ObjectPooler.I.Get(orbPrefab);
        var proj = go.GetComponent<Projectile>();
        proj.Launch(transform.position + dir * 0.5f, dir, damage * 3f, owner, true);
    }
}
