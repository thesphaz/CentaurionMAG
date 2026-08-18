using UnityEngine;

public class StarterSetup : MonoBehaviour
{
    // path inside Resources where a weapon prefab was created by bootstrapper
    // example: "Weapons/RapidBlaster"
    public string initialWeaponResourcePath = "Weapons/RapidBlaster";

    void Awake()
    {
        // Ensure Save exists
        SaveManager.Load();

        // ensure GameManager's PlayerTransform is assigned in-scene if present
        var player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            // Try to instantiate the Player prefab created by bootstrapper
            var pPrefab = Resources.Load<GameObject>(""); // none in Resources; try Prefabs folder
        }
        // Equip initial weapon at runtime via Resources
        var wgo = Resources.Load<GameObject>(initialWeaponResourcePath);
        if (wgo != null)
        {
            var playerObj = GameObject.FindObjectOfType<PlayerController>();
            if (playerObj != null)
            {
                var wb = wgo.GetComponent<WeaponBase>();
                // Equip by instantiating the prefab via PlayerController.EquipWeapon expects a WeaponBase prefab instance.
                playerObj.EquipWeapon(wb);
            }
        }
    }
}
