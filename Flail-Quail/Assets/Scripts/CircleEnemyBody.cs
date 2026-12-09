using UnityEngine;

public class CircleEnemyBody : MonoBehaviour
{
    public CirclePathEnemy cpe;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            cpe.health -= 1;
            Destroy(collision.gameObject);
        }
    }
}
