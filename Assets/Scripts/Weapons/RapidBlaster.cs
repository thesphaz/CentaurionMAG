using UnityEngine;

public class RapidBlaster : WeaponBase
{
    public GameObject projectilePrefab;
    public float spread = 10f;
    public int projectilesPerShot = 1;

    protected override void Attack()
    {
        if (!owner) return;
        var enemies = EnemyBase.FindNearby(owner.transform.position, 10f);
        Vector3 direction = enemies.Length > 0 ? (enemies[0].transform.position - transform.position).normalized : transform.forward;
        for (int i = 0; i < projectilesPerShot; i++)
        {
            Vector3 dir = Quaternion.Euler(0, Random.Range(-spread, spread), 0) * direction;
            var go = ObjectPooler.I.Get(projectilePrefab);
            var proj = go.GetComponent<Projectile>();
            proj.Launch(transform.position + dir * 0.5f, dir, damage, owner);
        }
    }
}
