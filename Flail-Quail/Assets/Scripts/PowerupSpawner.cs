using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerupSpawner : MonoBehaviour
{
    float secondsPassed;
    public float maxSecondsPassed;
    public List<GameObject> powerupPrefabs;
    public float randomHeight;

    void Start()
    {
        SpawnPowerup();
    }

    void Update()
    {
        if (secondsPassed > maxSecondsPassed)
        {
            SpawnPowerup();
            secondsPassed = 0;
        }

        secondsPassed += Time.deltaTime;
    }

    void SpawnPowerup()
    {
        int rand = Random.Range(0, powerupPrefabs.Count);

        GameObject newPipe = Instantiate(powerupPrefabs[rand]);
        float newRandomHeight = Random.Range(-randomHeight, randomHeight);
        newPipe.transform.position = transform.position + new Vector3(0, newRandomHeight, 0);
        Destroy(newPipe, 12);
    }
}
