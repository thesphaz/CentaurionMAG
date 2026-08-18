using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler I;
    void Awake() { I = this; }

    Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();

    public GameObject Get(GameObject prefab, Transform parent = null)
    {
        if (!pools.ContainsKey(prefab)) pools[prefab] = new Queue<GameObject>();
        var q = pools[prefab];
        if (q.Count > 0)
        {
            var go = q.Dequeue();
            go.SetActive(true);
            if (parent) go.transform.SetParent(parent, true);
            return go;
        }
        var inst = GameObject.Instantiate(prefab, parent);
        return inst;
    }

    public void Return(GameObject prefab, GameObject instance)
    {
        instance.SetActive(false);
        instance.transform.SetParent(transform, true);
        if (!pools.ContainsKey(prefab)) pools[prefab] = new Queue<GameObject>();
        pools[prefab].Enqueue(instance);
    }
}
