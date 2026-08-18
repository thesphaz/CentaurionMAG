// Assets/Editor/RoguelikeBootstrapper.cs
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public static class RoguelikeBootstrapper
{
    [MenuItem("Tools/Roguelike Kit/Generate Project")]
    public static void GenerateProject()
    {
        // folders
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/Weapons");
        EnsureFolder("Assets/Resources/Projectiles");
        EnsureFolder("Assets/Resources/XP");
        EnsureFolder("Assets/Scripts/Helpers");

        // ---------- Create Projectile Prefab ----------
        var projectileGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectileGO.name = "PRJ_Projectile";
        projectileGO.transform.localScale = Vector3.one * 0.25f;
        var projCollider = projectileGO.GetComponent<Collider>();
        projCollider.isTrigger = true;
        var proj = projectileGO.AddComponent<Projectile>();
        proj.speed = 18f;
        proj.life = 4f;
        // remove MeshCollider from primitive plane (if any) and add material simple
        var projPath = "Assets/Resources/Projectiles/Projectile.prefab";
        PrefabUtility.SaveAsPrefabAsset(projectileGO, projPath);
        Object.DestroyImmediate(projectileGO);

        // ---------- Create XP Orb Prefab ----------
        var xpGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        xpGO.name = "PRF_XPOrb";
        xpGO.transform.localScale = Vector3.one * 0.3f;
        var xpCol = xpGO.GetComponent<Collider>();
        xpCol.isTrigger = true;
        var xp = xpGO.AddComponent<XPOrb>();
        xp.attractionRange = 6f;
        xp.speed = 10f;
        var xpPath = "Assets/Resources/XPOrb.prefab"; // XPOrb.Spawn uses Resources.Load("XPOrb")
        PrefabUtility.SaveAsPrefabAsset(xpGO, xpPath);
        Object.DestroyImmediate(xpGO);

        // ---------- Create Blade prefab (for OrbitBlades) ----------
        var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
        blade.name = "PRF_Blade";
        blade.transform.localScale = new Vector3(0.15f, 0.02f, 0.6f);
        var bcol = blade.GetComponent<Collider>();
        bcol.isTrigger = true;
        blade.AddComponent<BladeHit>(); // small helper to damage on trigger
        var bladePath = "Assets/Prefabs/Blade.prefab";
        PrefabUtility.SaveAsPrefabAsset(blade, bladePath);
        Object.DestroyImmediate(blade);

        // ---------- Create RapidBlaster weapon prefab ----------
        var rapid = new GameObject("WP_RapidBlaster");
        var rbScript = rapid.AddComponent<RapidBlaster>();
        // assign projectile prefab by loading saved projectile prefab asset
        var projectileAsset = AssetDatabase.LoadAssetAtPath<GameObject>(projPath);
        if (projectileAsset != null)
            rbScript.projectilePrefab = projectileAsset;
        rbScript.attackSpeed = 6f;
        rbScript.damage = 6f;
        rbScript.projectilesPerShot = 1;
        var rapidPath = "Assets/Resources/Weapons/RapidBlaster.prefab";
        PrefabUtility.SaveAsPrefabAsset(rapid, rapidPath);
        Object.DestroyImmediate(rapid);

        // ---------- Create OrbitBlades weapon prefab ----------
        var orbit = new GameObject("WP_OrbitBlades");
        var orbitScript = orbit.AddComponent<OrbitBlades>();
        var bladePrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(bladePath);
        if (bladePrefabAsset != null) orbitScript.bladePrefab = bladePrefabAsset;
        orbitScript.attackSpeed = 1.4f;
        orbitScript.bladeCount = 3;
        var orbitPath = "Assets/Resources/Weapons/OrbitBlades.prefab";
        PrefabUtility.SaveAsPrefabAsset(orbit, orbitPath);
        Object.DestroyImmediate(orbit);

        // ---------- Create VoidOrb weapon prefab ----------
        var voidw = new GameObject("WP_VoidOrb");
        var voidScript = voidw.AddComponent<VoidOrb>();
        voidScript.orbPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(projPath);
        voidScript.attackSpeed = 0.7f;
        voidScript.damage = 45f;
        var voidPath = "Assets/Resources/Weapons/VoidOrb.prefab";
        PrefabUtility.SaveAsPrefabAsset(voidw, voidPath);
        Object.DestroyImmediate(voidw);

        // ---------- Create LightningCore ----------
        var light = new GameObject("WP_LightningCore");
        var lightScript = light.AddComponent<LightningCore>();
        lightScript.attackSpeed = 1f;
        lightScript.damage = 18f;
        var lightPath = "Assets/Resources/Weapons/LightningCore.prefab";
        PrefabUtility.SaveAsPrefabAsset(light, lightPath);
        Object.DestroyImmediate(light);

        // ---------- Create Shockwave ----------
        var shock = new GameObject("WP_Shockwave");
        var shockScript = shock.AddComponent<Shockwave>();
        shockScript.cooldown = 3f;
        shockScript.damage = 35f;
        var shockPath = "Assets/Resources/Weapons/Shockwave.prefab";
        PrefabUtility.SaveAsPrefabAsset(shock, shockPath);
        Object.DestroyImmediate(shock);

        // ---------- Create Player prefab ----------
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.localScale = Vector3.one * 1.2f;
        var rb = player.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        var pc = player.AddComponent<PlayerController>();
        // leave startingWeapons empty — StarterSetup will equip at runtime from Resources
        var playerPath = "Assets/Prefabs/Player.prefab";
        PrefabUtility.SaveAsPrefabAsset(player, playerPath);
        Object.DestroyImmediate(player);

        // ---------- Create Basic Enemy prefabs ----------
        CreateEnemyPrefab("ENM_Basic", PrimitiveType.Cube, 20f, 3.6f, 8f, "Assets/Prefabs/ENM_Basic.prefab");
        CreateEnemyPrefab("ENM_Tank", PrimitiveType.Capsule, 120f, 1.6f, 18f, "Assets/Prefabs/ENM_Tank.prefab");
        CreateEnemyPrefab("ENM_Ranged", PrimitiveType.Sphere, 35f, 2.2f, 10f, "Assets/Prefabs/ENM_Ranged.prefab");

        // ---------- Create UpgradeDatabase asset and populate ----------
        var db = ScriptableObject.CreateInstance<UpgradeDatabase>();
        db.all = new List<Upgrade>();
        PopulateUpgradeDatabase(db);
        var dbPath = "Assets/UpgradeDatabase.asset";
        AssetDatabase.CreateAsset(db, dbPath);

        // ---------- Create GameManager and ObjectPooler in scene ----------
        var sceneGM = new GameObject("GameManager");
        var gm = sceneGM.AddComponent<GameManager>();
        // Starter Setup to equip RapidBlaster from Resources at runtime.
        var starter = sceneGM.AddComponent<StarterSetup>();
        starter.initialWeaponResourcePath = "Weapons/RapidBlaster";
        // ObjectPooler
        var pool = new GameObject("ObjectPooler");
        pool.AddComponent<ObjectPooler>();

        // EnemySpawner
        var spawnerGO = new GameObject("EnemySpawner");
        var spawner = spawnerGO.AddComponent<EnemySpawner>();
        // create spawnpoints in circle
        var spawnPoints = new List<Transform>();
        for (int i = 0; i < 8; i++)
        {
            var sp = new GameObject("SpawnPoint_" + i);
            sp.transform.position = new Vector3(Mathf.Cos(i * Mathf.PI * 2f / 8f), 0, Mathf.Sin(i * Mathf.PI * 2f / 8f)) * 18f;
            sp.transform.parent = spawnerGO.transform;
            spawnPoints.Add(sp.transform);
        }
        spawner.spawnPoints = spawnPoints.ToArray();
        // assign enemy prefabs
        var enBasic = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ENM_Basic.prefab");
        var enTank = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ENM_Tank.prefab");
        var enRanged = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ENM_Ranged.prefab");
        spawner.enemyPrefabs = new GameObject[] { enBasic, enTank, enRanged };

        // ---------- Save and refresh ----------
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Roguelike Kit", "Generation complete. You should see prefabs in Assets/Prefabs and Resources folders and GameManager/ObjectPooler/EnemySpawner added to the Scene.", "OK");
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            var parent = Path.GetDirectoryName(path);
            var name = Path.GetFileName(path);
            if (parent == path) return;
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    static void CreateEnemyPrefab(string name, PrimitiveType prim, float hp, float speed, float damage, string savePath)
    {
        var go = GameObject.CreatePrimitive(prim);
        go.name = name;
        go.transform.localScale = Vector3.one * 1.0f;
        var rb = go.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        var eb = go.AddComponent<EnemyBase>();
        eb.health = hp;
        eb.speed = speed;
        eb.damage = damage;
        PrefabUtility.SaveAsPrefabAsset(go, savePath);
        Object.DestroyImmediate(go);
    }

    static void PopulateUpgradeDatabase(UpgradeDatabase db)
    {
        // 40+ varied upgrades (examples)
        void Add(string id, string title, string desc, UpgradeType type, float value)
        {
            var u = new Upgrade();
            u.id = id; u.title = title; u.description = desc; u.type = type; u.value = value;
            db.all.Add(u);
        }

        Add("dmg_small", "Bolt: +3 Damage", "Increase projectile damage by 3.", UpgradeType.IncreaseDamage, 3f);
        Add("dmg_mid", "Shard: +8 Damage", "Increase projectile damage by 8.", UpgradeType.IncreaseDamage, 8f);
        Add("atkspd_small", "Tempo: +0.6 AS", "Increase attack speed slightly.", UpgradeType.IncreaseAttackSpeed, 0.6f);
        Add("atkspd_mid", "Haste: +1.2 AS", "Increase attack speed more.", UpgradeType.IncreaseAttackSpeed, 1.2f);
        Add("mov_spd", "Fleetfoot: +1.2 Speed", "Increase movement speed.", UpgradeType.IncreaseMovementSpeed, 1.2f);
        Add("hp_small", "Vitality: +15 HP", "Increase maximum health.", UpgradeType.IncreaseMaxHealth, 15f);
        Add("xp_range", "Magnet: +2 XP Range", "Increase XP pickup attraction range.", UpgradeType.IncreaseXPRange, 2f);
        Add("add_proj", "Double Tap: +1 Projectile", "Fire one extra projectile per shot.", UpgradeType.AddProjectiles, 1f);
        Add("pierce", "Piercing Rounds", "Projectiles pierce one enemy.", UpgradeType.PierceProjectiles, 1f);
        Add("explode", "Shatter: On hit explode", "Projectiles cause small explosions.", UpgradeType.ExplodeOnHit, 0.5f);
        Add("orbit_more", "Extra Orbitals", "Gain an additional orbiting blade.", UpgradeType.OrbitCount, 1f);
        Add("area_dmg", "Aura: +6 DPS", "Apply small damage aura around player.", UpgradeType.AreaDamage, 6f);
        Add("chance_light", "Stormcaller", "Chance to summon lightning on hit.", UpgradeType.ChanceLightning, 0.08f);
        Add("chance_freeze", "Frostbite", "Chance to freeze enemies on hit.", UpgradeType.ChanceFreeze, 0.06f);
        Add("dash_dist", "Blink: +1.2 Dash", "Increase dash distance.", UpgradeType.IncreaseDash, 1.2f);
        Add("pickup", "Vacuum: +2 Pickup", "Increase pickup range.", UpgradeType.IncreasePickupRange, 2f);
        Add("gold_gain", "Greed: +10% Gold", "Increase gold gained.", UpgradeType.IncreaseGold, 0.1f);
        Add("healing", "Lifesteal", "Gain small heal on kill.", UpgradeType.IncreaseHealing, 2f);
        Add("cd_reduce", "Celerity", "Reduce ability cooldowns.", UpgradeType.ReduceCooldown, 0.1f);
        // Add more smaller steps and variation
        for (int i = 0; i < 18; i++)
        {
            Add("minor_dmg_" + i, "Minor Damage +" + (i + 1), "Small damage boost.", UpgradeType.IncreaseDamage, 1f + i * 0.6f);
        }
    }
}
