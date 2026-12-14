using UnityEngine;

public class EggsSpawner : MonoBehaviour
{
    float secondsPassed;
    public float maxSecondsPassed;
    public float jumpVelocity;
    public GameObject eggsPrefab;
    Rigidbody2D rigidBody2D;
    public bool on = false;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();

    }

    void Start()
    {
        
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
            spawnEggs();
            secondsPassed = 0;
        }
    }

    void spawnEggs()
    {
        GameObject newEgg1 = Instantiate(eggsPrefab);
        newEgg1.transform.position = transform.position;
        newEgg1.transform.rotation = transform.rotation;
        newEgg1.tag = "Egg Copy 1";
        newEgg1.transform.Rotate(0.0f, 0.0f, 45.0f);
        Destroy(newEgg1, 5);
        GameObject newEgg2 = Instantiate(eggsPrefab);
        newEgg2.transform.position = transform.position;
        newEgg2.transform.rotation = transform.rotation;
        newEgg2.tag = "Egg Copy 2";
        newEgg2.transform.Rotate(0.0f, 0.0f, 30.0f);
        Destroy(newEgg2, 5);
        GameObject newEgg3 = Instantiate(eggsPrefab);
        newEgg3.transform.position = transform.position;
        newEgg3.transform.rotation = transform.rotation;
        newEgg3.tag = "Egg Copy 3";
        newEgg3.transform.Rotate(0.0f, 0.0f, 0.0f);
        Destroy(newEgg3, 5);
        GameObject newEgg4 = Instantiate(eggsPrefab);
        newEgg4.transform.position = transform.position;
        newEgg4.transform.rotation = transform.rotation;
        newEgg4.tag = "Egg Copy 4";
        newEgg4.transform.Rotate(0.0f, 0.0f, -30.0f);
        Destroy(newEgg4, 5);
        GameObject newEgg5 = Instantiate(eggsPrefab);
        newEgg5.transform.position = transform.position;
        newEgg5.transform.rotation = transform.rotation;
        newEgg5.tag = "Egg Copy 5";
        newEgg5.transform.Rotate(0.0f, 0.0f, -45.0f);
        Destroy(newEgg5, 5);
    }

    void Jump()
    {
        rigidBody2D.linearVelocity = Vector2.up * jumpVelocity;
    }
}
