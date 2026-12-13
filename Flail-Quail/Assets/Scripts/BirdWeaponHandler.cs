
using TMPro;
using UnityEngine;

public class BirdWeaponHandler : MonoBehaviour
{
    public GameObject normalBullet;
    public GameObject eggSpreadShotPrefab;
    public GameObject seedPrefab;
    public GameObject cattailPrefab;
    public GameObject breadPrefab;

    public TMP_Text numBullet;

    int CurrentAmmo = 100;
    int MaxAmmo = 100;

    [Header("Machine Gun Settings")]
    public bool isMachineGun = false;
    public float fireRate = 0.1f;
    public float machineGunDuration = 2f;

    private float NextFireTime = 0f;
    private float machineGunEndTime = 0f;

    void Start()
    {
        UpdateAmmoUI();
    }

    void Update()
    {
        // Machine Gun Timer
        if (isMachineGun && Time.time >= machineGunEndTime)
        {
            isMachineGun = false;
            UpdateAmmoUI();
        }

        // Normal Egg Shooting
        if (!isMachineGun && CurrentAmmo > 0)
        {
            if ((Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Space)) ||
                Input.GetKeyDown(KeyCode.Alpha1))
            {
                spawnEgg();
                CurrentAmmo--;
                UpdateAmmoUI();
            }
        }

        // Weapon Selection
        if (Input.GetKey(KeyCode.Alpha2) && isMachineGun)
        {
            if (Time.time >= NextFireTime)
            {
                Instantiate(seedPrefab, transform.position, Quaternion.identity);
                NextFireTime = Time.time + fireRate;
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SpawnEggSpreadShot();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SpawnBread();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SpawnCattail();
        }

        // Update Machine Gun UI
        if (isMachineGun)
        {
            UpdateAmmoUI();
        }
    }

    public void ActivateMachineGun(float duration)
    {
        if (isMachineGun)
            return;

        isMachineGun = true;
        machineGunEndTime = Time.time + duration;
        UpdateAmmoUI();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Ammo":
                // Ammo gain
                break;

            case "Cattail Power-Up":
                GameObject.Find("Cattail Spawner").GetComponent<CattailSpawner>().on = true;
                break;

            case "Bread Power-Up":
                // Ammo gain
                break;

            case "Eggs Power-Up":
                // Ammo gain
                break;

            case "Seeds Power-Up":
                ActivateMachineGun(machineGunDuration);
                break;
        }
    }

    void SpawnEggSpreadShot()
    {
        float[] angles = { 45f, 30f, 0f, -30f, -45f };

        foreach (float angle in angles)
        {
            GameObject newEgg = Instantiate(eggSpreadShotPrefab, transform.position, transform.rotation);
            newEgg.transform.Rotate(0f, 0f, angle);
            newEgg.tag = "Egg Copy 3";
            Destroy(newEgg, 5f);
        }
    }

    void SpawnCattail()
    {
        GameObject newCattail = Instantiate(cattailPrefab, transform.position, transform.rotation);
        Destroy(newCattail, 1f);
    }

    void SpawnBread()
    {
        GameObject newBread = Instantiate(breadPrefab, transform.position, transform.rotation);
        Destroy(newBread, 5f);
    }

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

    public void AddAmmo(int amount)
    {
        CurrentAmmo += amount;
        CurrentAmmo = Mathf.Min(CurrentAmmo, MaxAmmo);
        UpdateAmmoUI();
    }

    void spawnEgg()
    {
        Instantiate(normalBullet, transform.position, Quaternion.identity);
    }
}
