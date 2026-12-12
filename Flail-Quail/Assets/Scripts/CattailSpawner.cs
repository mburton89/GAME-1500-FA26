using JetBrains.Annotations;
using UnityEngine;

public class CattailSpawner : MonoBehaviour
{
    float secondsPassed;
    public float maxSecondsPassed;
    public float jumpVelocity;
    public GameObject cattailPrefab;
    Rigidbody2D rigidBody2D;
    public bool on = false;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        secondsPassed += Time.deltaTime;
        if (Input.GetMouseButtonDown(0))
        {
            Jump();
        }
        if (Input.GetMouseButtonDown(1) && on == true && secondsPassed >= maxSecondsPassed)
        {
            spawnCattail();
            secondsPassed = 0;
        }
    }

    void spawnCattail()
    {
        GameObject newCattail = Instantiate(cattailPrefab);
        newCattail.transform.position = transform.position;
        Destroy(newCattail, 1);
    }

    void Jump()
    {
        rigidBody2D.linearVelocity = Vector2.up * jumpVelocity;
    }
}
