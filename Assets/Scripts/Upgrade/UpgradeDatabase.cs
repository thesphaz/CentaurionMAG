using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/UpgradeDatabase")]
public class UpgradeDatabase : ScriptableObject
{
    public List<Upgrade> all = new List<Upgrade>();

    public Upgrade[] GetRandomUpgrades(int count)
    {
        var list = new List<Upgrade>(all);
        var outArr = new List<Upgrade>();
        for (int i = 0; i < count && list.Count > 0; i++)
        {
            int idx = Random.Range(0, list.Count);
            outArr.Add(list[idx]);
            list.RemoveAt(idx);
        }
        return outArr.ToArray();
    }
}
