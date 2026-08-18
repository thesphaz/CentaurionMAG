using UnityEngine;

public class XPOrb : MonoBehaviour
{
    public int xpValue = 5;
    public float attractionRange = 6f;
    public float speed = 8f;
    static GameObject prefabRef;

    public static void Spawn(Vector3 pos, int xp)
    {
        if (prefabRef == null) prefabRef = Resources.Load<GameObject>("XPOrb");
        var go = ObjectPooler.I.Get(prefabRef);
        var orb = go.GetComponent<XPOrb>();
        orb.transform.position = pos + Vector3.up * 0.5f;
        orb.xpValue = xp;
        go.SetActive(true);
    }

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        var player = GameManager.I.PlayerTransform;
        if (!player) return;
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist < attractionRange)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position + Vector3.up * 1f, speed * Time.deltaTime);
            if (dist < 1f)
            {
                // collect
                LevelingSystem.I.GiveXP(xpValue);
                ObjectPooler.I.Return(Resources.Load<GameObject>("XPOrb"), gameObject);
            }
        }
    }
}
