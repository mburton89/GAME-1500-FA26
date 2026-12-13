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
    public TMP_Text numBullet;
    int CurrentAmmo = 100;
    int MaxAmmo = 100; //might not have this

    private void Start()
    {
        UpdateAmmoUI();
    }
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

        //only shoot if i have at least 1 bullet
        if ((Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Space)) && CurrentAmmo > 0)
        {
            spawnEgg();
            CurrentAmmo--;
            UpdateAmmoUI();
        }

    }

    //TELLS YOU HOW MANY BULLETS YOU HAVE

    void UpdateAmmoUI()
    {
        if (numBullet != null)
        {
            numBullet.text = "Ammo: " + CurrentAmmo;
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            HandleTakingDamage(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            HandleTakingDamage(2);
        }
    }


    //ADDS AMMO
    public void AddAmmo(int amount)
    {
        CurrentAmmo += amount;

        //max ammo?
        if (CurrentAmmo < MaxAmmo)
        {
            CurrentAmmo = MaxAmmo;
        }
        UpdateAmmoUI();
    }

    void spawnEgg()
    {
        Instantiate(EggPrefab, transform.position, Quaternion.identity);
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleTakingDamage(1);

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
           HandleTakingDamage(1);   
        }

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




}
