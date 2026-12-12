using UnityEngine;

public class BreadSpawner : MonoBehaviour
{
    float secondsPassed;
    public float maxSecondsPassed;
    public float jumpVelocity;
    public GameObject breadPrefab;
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
            spawnBread();
            secondsPassed = 0;
        }
    }

    void spawnBread()
    {
        GameObject newBread = Instantiate(breadPrefab);
        newBread.transform.position = transform.position;
        Destroy(newBread, 5);
    }

    void Jump()
    {
        rigidBody2D.linearVelocity = Vector2.up * jumpVelocity;
    }
}
