using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Bird : MonoBehaviour
{
    public float jumpVelocity;
    public AudioSource jumpSound;
    public AudioSource hurtSound;
    Rigidbody2D rigidBody2D;


    public GameObject EggPrefab;
    public GameObject seedPrefab;
    
    int CurrentAmmo = 100;
    int MaxAmmo = 100; //might not have this
    public TMP_Text numBullet;


    public bool isMachineGun = false;
    public float fireRate = 0.1f;
    private float NextFireTime = 0f;
    private float machineGunEndTime = 0f;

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
        
        //machine gun timer
        if (isMachineGun && Time.time >= machineGunEndTime)
            {
                isMachineGun = false;
                UpdateAmmoUI();
            }
        if (isMachineGun)
        {

            UpdateAmmoUI();

            //Power-up ON
            if (Input.GetMouseButton(1) && Time.time > NextFireTime)
            {
                shoot(seedPrefab);
                NextFireTime = Time.time + fireRate;
            }

        }
        else
        {
            //Power-up OFF
            if(Input.GetMouseButtonDown(1) && CurrentAmmo > 0)
            {
                shoot(EggPrefab);
                CurrentAmmo--;
                UpdateAmmoUI();
            }
        }

        //TEST RUN FOR MACHINE GUN KEY: M
        if (Input.GetKeyDown(KeyCode.M))
        {
            ActivateMachineGun(2f);
        }

    }


    void shoot(GameObject bulletToSpawn)
    {
        Instantiate(bulletToSpawn, transform.position, Quaternion.identity);
    }

    public void ActivateMachineGun(float duration)
    {
        if(isMachineGun)
        {
            return;
        }
        isMachineGun=true;
        machineGunEndTime = Time.time + duration;
    }


    //TELLS YOU HOW MANY BULLETS YOU HAVE

    void UpdateAmmoUI()
    {
        if (numBullet != null)
        {
            if (isMachineGun)
            {
                float timeleft = machineGunEndTime - Time.time;
                numBullet.text = "POWER OF SEED: " + timeleft.ToString("F1") + "s";
            }
            else
            {
                numBullet.text = "Ammo: " + CurrentAmmo;
            }
                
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
