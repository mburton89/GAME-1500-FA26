using JetBrains.Annotations;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject pizzaEnemy;
    public float spawnTimer;
    public float timeBetweenSpawns;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnTimer = timeBetweenSpawns;
    }

    // Update is called once per frame
    void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0)
        {
            SpawnEnemy();
            spawnTimer = timeBetweenSpawns;
        }
    }

    void SpawnEnemy()
    {
        float randomHeight = Random.Range(-5f, 5f);
        GameObject enemy = Instantiate(pizzaEnemy);
        enemy.transform.position = new Vector2(transform.position.x, randomHeight);
    }
}
