using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Bird : MonoBehaviour
{
    public float jumpVelocity;
    public AudioSource jumpSound;
    public AudioSource hurtSound;
    Rigidbody2D rigidBody2D;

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
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Ammo":
                //Ammo gain
                break;
            case "Cattail Power-Up":
                GameObject.Find("Cattail Spawner").GetComponent<CattailSpawner>().on = true;
                break;
            case "Bread Power-Up":
                //Ammo gain
                break;
            case "Eggs Power-Up":
                //Ammo gain
                break;
            case "Seeds Power-Up":
                //Activate seed power-up
                break;
        }
        Lose();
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
