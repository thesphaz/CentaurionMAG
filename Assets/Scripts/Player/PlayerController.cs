using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float maxHealth = 100f;
    public float health;
    public float xpRange = 6f;
    public Transform pivot; // used by camera
    public List<WeaponBase> startingWeapons = new List<WeaponBase>();

    Rigidbody rb;
    public List<WeaponBase> weapons = new List<WeaponBase>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        health = maxHealth;
    }

    void Start()
    {
        foreach (var w in startingWeapons) EquipWeapon(w);
    }

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized;
        Vector3 camForward = Camera.main.transform.forward; camForward.y = 0; camForward.Normalize();
        Vector3 camRight = Camera.main.transform.right; camRight.y = 0; camRight.Normalize();
        Vector3 desired = (camForward * input.z + camRight * input.x) * moveSpeed;
        rb.velocity = new Vector3(desired.x, rb.velocity.y, desired.z);

        // rotate to movement direction if moving
        if (desired.sqrMagnitude > 0.1f)
        {
            transform.forward = Vector3.Lerp(transform.forward, new Vector3(desired.x, 0, desired.z).normalized, 0.2f);
        }
    }

    public void EquipWeapon(WeaponBase weaponPrefab)
    {
        var w = Instantiate(weaponPrefab, transform);
        w.Initialize(this);
        weapons.Add(w);
    }

    public void ApplyDamage(float dmg, bool critical = false)
    {
        health -= dmg;
        if (health <= 0) Die();
        // TODO: show damage popup, screen flash
    }

    void Die()
    {
        // end run
        Debug.Log("Player died");
        // Save stats + restart logic here
    }

    public void Heal(float amt)
    {
        health = Mathf.Min(maxHealth, health + amt);
    }

    public Vector3 GetPosition() => transform.position;
}
