using System.Collections.Generic;
using UnityEngine;

public class spawnManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemyPrefabList;
    private Dictionary<float, GameObject> enemyPrefabs;

    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private float difficulty;
    [SerializeField] private float currentBudget;

    [SerializeField] private float strongerChange = 0.1f;

    [SerializeField] private float cooldown = 1f;

    [SerializeField] private float enemyToSpawn;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyPrefabs = new Dictionary<float, GameObject>();
        enemyPrefabs.Add(1f, enemyPrefabList[0]); // Weaker enemy prefab
        enemyPrefabs.Add(3f, enemyPrefabList[1]); // Stronger enemy prefab
        enemyToSpawn = GetRandomEnemy();
    }

    // Update is called once per frame
    void Update()
    {

        cooldown -= Time.deltaTime;
        if (cooldown < 0f)
        {
            currentBudget += (difficulty / 60f);
            cooldown = 1f;
            difficulty += 0.25f;
        }

        while (currentBudget > 1)
        {

            if (currentBudget >= enemyToSpawn)
            {
                Vector2 spawnPosition = GetRandomPointOnCircle(spawnRadius);
                Instantiate(enemyPrefabs[enemyToSpawn], spawnPosition, Quaternion.identity);
                currentBudget -= enemyToSpawn;
                enemyToSpawn = GetRandomEnemy();
            }
            else
            {
                break;
            }
        }
    }

    Vector2 GetRandomPointOnCircle(float radius)
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float x = Mathf.Cos(angle) * radius;
        float y = Mathf.Sin(angle) * radius;

        return new Vector2(x, y);
    }

    float GetRandomEnemy()
    {
        if (difficulty < 50f)
        {
            return 1; // Return a weaker enemy prefab
        }
        float randomValue = Random.Range(0f, 1f);
        if (randomValue <= strongerChange)
        {
            // Return a stronger enemy prefab
            return 3;
        }
        else
        {
            // Return a weaker enemy prefab
            return 1;
        }
    }
}
