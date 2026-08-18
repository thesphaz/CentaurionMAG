using UnityEngine;
using System.Collections.Generic;

public class EnemyBase : MonoBehaviour
{
    public float health = 20f;
    public float speed = 3f;
    public float damage = 10f;
    public bool isElite = false;
    Rigidbody rb;
    static List<EnemyBase> all = new List<EnemyBase>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        if (!all.Contains(this)) all.Add(this);
    }

    void OnDisable()
    {
        if (all.Contains(this)) all.Remove(this);
    }

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        if (GameManager.I.PlayerTransform == null) return;
        Vector3 dir = (GameManager.I.PlayerTransform.position - transform.position).normalized;
        rb.velocity = new Vector3(dir.x, 0, dir.z) * speed;
    }

    public static EnemyBase[] FindNearby(Vector3 pos, float range)
    {
        var list = new List<EnemyBase>();
        foreach (var e in all)
            if (Vector3.SqrMagnitude(e.transform.position - pos) <= range * range)
                list.Add(e);
        list.Sort((a, b) => (int)((a.transform.position - pos).sqrMagnitude - (b.transform.position - pos).sqrMagnitude));
        return list.ToArray();
    }

    public void TakeDamage(float d, bool critical = false)
    {
        health -= d;
        // TODO: damage popup, hit effect
        if (health <= 0) Die();
    }

    public void ApplyImpulse(Vector3 force)
    {
        rb.AddForce(force, ForceMode.Impulse);
    }

    void Die()
    {
        // spawn xp orb
        StatsManager.AddKill();
        // simple XP orb instantiation:
        XPOrb.Spawn(transform.position, Mathf.RoundToInt(5 + Random.value * 8));
        gameObject.SetActive(false);
    }
}
