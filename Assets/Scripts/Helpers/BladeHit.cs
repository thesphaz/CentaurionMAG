using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BladeHit : MonoBehaviour
{
    public float damage = 8f;
    public float hitCooldown = 0.15f;
    float lastHit = -99f;

    void OnTriggerEnter(Collider other)
    {
        if (Time.time - lastHit < hitCooldown) return;
        var e = other.GetComponent<EnemyBase>();
        if (e != null)
        {
            e.TakeDamage(damage);
            lastHit = Time.time;
        }
    }
}
