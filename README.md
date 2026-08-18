# CentaurionMAG - Roguelike Kit Bootstrap

This branch contains an initial Unity-ready roguelike kit: scripts and an Editor bootstrapper that generates prefabs, resources, and a sample scene setup for a fast-paced 3D roguelike survival game.

Setup
1. Open this repository in Unity (2020.3 LTS or newer recommended). Clone or download the repo.
2. Open the project in Unity and let it compile.
3. In the Unity Editor, open any scene or create a new one, then select Tools → Roguelike Kit → Generate Project.
   - The generator will create prefabs in Assets/Prefabs and Resources and add GameManager, ObjectPooler, and EnemySpawner objects to the Scene.
4. Inspect the GameManager in the Scene and drag the Player (if present) into the PlayerTransform field.
5. Press Play. The starter kit will auto-equip the RapidBlaster and spawn enemies.

Notes
- The assets are placeholder primitives and scripts. Replace models, sounds, and VFX as desired.
- Populate the UpgradeDatabase asset (Assets/UpgradeDatabase.asset) with icons and tweak values in the inspector.
- When generating the project, ensure that the scripts compile without errors.

Branch: roguelike-kit/bootstrap — initial commit on main with scripts and editor tool.
