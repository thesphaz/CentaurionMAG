using UnityEngine;

public class OrbitBlades : WeaponBase
{
    public GameObject bladePrefab;
    public int bladeCount = 3;
    public float radius = 1.8f;
    Transform[] blades;

    public override void Initialize(PlayerController p)
    {
        base.Initialize(p);
        blades = new Transform[bladeCount];
        for (int i = 0; i < bladeCount; i++)
        {
            var b = Instantiate(bladePrefab, transform);
            blades[i] = b.transform;
        }
    }

    protected override void Attack()
    {
        // blades simply spin and damage handled via their collider
    }

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        base.Update();
        for (int i = 0; i < blades.Length; i++)
        {
            float angle = (Time.time * 360f * attackSpeed / 2f) + (360f / blades.Length) * i;
            Vector3 pos = transform.position + Quaternion.Euler(0, angle, 0) * (Vector3.forward * radius);
            blades[i].position = Vector3.Lerp(blades[i].position, pos, Time.deltaTime * 12f);
            blades[i].LookAt(transform.position);
        }
    }
}
