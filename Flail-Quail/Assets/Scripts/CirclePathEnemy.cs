using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CirclePathEnemy : MonoBehaviour
{
    public int health = 15;
    public float speed = 5;
    public float rotationSpeed = 50;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Movement();

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    void Movement()
    {
        transform.position = new Vector2(transform.position.x - (speed * Time.deltaTime), transform.position.y);

        transform.RotateAround(transform.position, Vector3.forward, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<GiveDamage>())
        {
            health -= 1;

            health -= collision.gameObject.GetComponent<GiveDamage>().extraDamageToGive;

            Destroy(collision.gameObject);
        }
    }
}
