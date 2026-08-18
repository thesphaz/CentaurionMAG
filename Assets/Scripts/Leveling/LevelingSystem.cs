using UnityEngine;
using System.Collections.Generic;

public class LevelingSystem : MonoBehaviour
{
    public static LevelingSystem I;
    public int level = 1;
    public int xp = 0;
    public int xpToNext = 20;
    public UpgradeDatabase upgradeDB;
    public GameObject levelUpUI; // assign prefab

    void Awake() { I = this; }

    public void GiveXP(int amount)
    {
        if (GameManager.I.IsPaused) return;
        xp += amount;
        while (xp >= xpToNext)
        {
            xp -= xpToNext;
            level++;
            xpToNext = Mathf.RoundToInt(xpToNext * 1.4f);
            OnLevelUp();
        }
    }

    void OnLevelUp()
    {
        Debug.Log("Level up to " + level);
        // Pause and show pick
        GameManager.I.PauseGame();
        var ui = Instantiate(levelUpUI);
        var uiScript = ui.GetComponent<LevelUpUI>();
        uiScript.ShowOptions(upgradeDB.GetRandomUpgrades(3 + Random.Range(0, 3)));
    }
}
