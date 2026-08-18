using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    protected PlayerController owner;
    public float damage = 10f;
    public float attackSpeed = 1f;
    public int level = 1;
    protected float timer = 0f;

    public virtual void Initialize(PlayerController p)
    {
        owner = p;
    }

    protected virtual void Update()
    {
        if (GameManager.I.IsPaused) return;
        timer += Time.deltaTime;
        if (timer >= 1f / attackSpeed)
        {
            timer = 0f;
            Attack();
        }
    }

    protected abstract void Attack();

    public virtual void Upgrade(Upgrade u)
    {
        // default interactions
        if (u.type == UpgradeType.IncreaseDamage) damage += u.value;
        if (u.type == UpgradeType.IncreaseAttackSpeed) attackSpeed += u.value;
    }
}
