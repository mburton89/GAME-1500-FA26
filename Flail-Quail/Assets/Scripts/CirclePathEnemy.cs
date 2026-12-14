
using UnityEngine;
using System.Collections;

public class CirclePathEnemy : MonoBehaviour
{
    public int health;
    public float speed = 5;
    public float rotationSpeed = 50;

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
        transform.position = new Vector2(
            transform.position.x - (speed * Time.deltaTime),
            transform.position.y
        );

        transform.RotateAround(transform.position, Vector3.forward, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GiveDamage damage = collision.gameObject.GetComponent<GiveDamage>();

        if (damage != null)
        {
            health -= 1;
            health -= damage.extraDamageToGive;

            Destroy(collision.gameObject);
        }
    }


}
