using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject[] enemyPrefabs;
    public float baseSpawnRate = 1f;
    float timer;
    public float difficultyMultiplier = 1f;

    void Update()
    {
        if (GameManager.I.IsPaused) return;
        timer += Time.deltaTime * (1f + GameManager.I.RunTime / 60f);
        if (timer >= baseSpawnRate / difficultyMultiplier)
        {
            timer = 0;
            SpawnWave();
        }
    }

    void SpawnWave()
    {
        int count = 1 + Mathf.FloorToInt(GameManager.I.RunTime / 20f);
        for (int i = 0; i < count; i++)
        {
            var spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
            var prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            var go = ObjectPooler.I.Get(prefab);
            go.transform.position = spawn.position + Vector3.up * 0.5f;
        }
    }
}
