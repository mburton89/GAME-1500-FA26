using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Bird : MonoBehaviour
{
    public float jumpVelocity;
    public AudioSource jumpSound;
    public AudioSource hurtSound;
    public GameObject EggPrefab;
    Rigidbody2D rigidBody2D;

    public int playerTotalHeatlh;

    public HealthBar playerHealthBar;

    public int TotalHeatlh;

    public float maxYPosition;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Jump();
        }

        if (transform.position.y > maxYPosition)
        {
            rigidBody2D.linearVelocity = Vector2.zero;
            transform.position = new Vector3(transform.position.x, maxYPosition, transform.position.z);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //HandleTakingDamage(1);
        hurtSound.Play();
        Lose();
    }


    void spawnEgg()
    {
        Instantiate(EggPrefab, transform.position, Quaternion.identity);
    }

    public void HandleTakingDamage(int DamageToTake)
    {
        playerTotalHeatlh -= DamageToTake;
        Debug.Log("health " + playerTotalHeatlh);
        if (playerTotalHeatlh <= 0)
        {
            Lose();
        }

        playerHealthBar.TakeDamage(DamageToTake);

    }

    void Jump()
    {
        rigidBody2D.linearVelocity = Vector2.up * jumpVelocity;
        jumpSound.pitch = Random.Range(0.9f, 1.1f);
        jumpSound.Play();
    }

    void Lose()
    {
        hurtSound.Play();
        GameManager.Instance.GameOver();

    }

}
