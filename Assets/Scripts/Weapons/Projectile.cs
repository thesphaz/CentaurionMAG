using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 12f;
    public float life = 6f;
    public float damage = 10f;
    public bool pierce = false;
    public GameObject hitEffect;
    Transform t;
    float timer;
    PlayerController owner;

    void Awake() { t = transform; }

    public void Launch(Vector3 pos, Vector3 dir, float dmg, PlayerController p, bool _pierce = false)
    {
        transform.position = pos;
        transform.rotation = Quaternion.LookRotation(dir);
        damage = dmg;
        owner = p;
        pierce = _pierce;
        timer = 0;
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        transform.position += transform.forward * speed * Time.deltaTime;
        timer += Time.deltaTime;
        if (timer > life) Despawn();
    }

    void OnTriggerEnter(Collider other)
    {
        var e = other.GetComponent<EnemyBase>();
        if (e != null)
        {
            e.TakeDamage(damage);
            if (hitEffect) Instantiate(hitEffect, transform.position, Quaternion.identity);
            if (!pierce) Despawn();
        }
    }

    void Despawn()
    {
        gameObject.SetActive(false);
    }
}
