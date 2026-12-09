using UnityEngine;

public class PizzaEnemy : MonoBehaviour
{
    public int health = 1;
    public float speed = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Movement();

        if(health <= 0)
        {
            Destroy(this);
        }
    }

    void Movement()
    {
        transform.position = new Vector2(transform.position.x - (speed * Time.deltaTime), transform.position.y);
    }
}
