using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs = new GameObject[0];

    private int spawnedCount;

    public GameObject CreateEnemy(string type)
    {
        foreach (GameObject prefab in enemyPrefabs)
        {
            if (prefab == null || prefab.name != type)
            {
                continue;
            }

            int column = spawnedCount % 3;
            int row = spawnedCount / 3;
            Vector3 position = new Vector3((column - 1) * 2.5f, 1f, row * 3f);

            GameObject enemy = Instantiate(prefab, position, Quaternion.identity);
            spawnedCount++;

            Debug.Log("Створено ворога: " + type);
            return enemy;
        }

        throw new ArgumentException("Невідомий тип ворога: " + type);
    }

    void OnGUI()
    {
        for (int i = 0; i < enemyPrefabs.Length; i++)
        {
            GameObject prefab = enemyPrefabs[i];
            if (prefab == null)
            {
                continue;
            }

            if (GUI.Button(new Rect(20, 20 + i * 38, 180, 30), "Spawn " + prefab.name))
            {
                CreateEnemy(prefab.name);
            }
        }
    }
}