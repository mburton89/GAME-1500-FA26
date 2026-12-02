using UnityEngine;

public class PizzaEnemy : MonoBehaviour
{
    public int health = 1;
    public Rigidbody2D rb;
    public float speed = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    void Movement()
    {
        rb.linearVelocityX = -speed;
    }
}
