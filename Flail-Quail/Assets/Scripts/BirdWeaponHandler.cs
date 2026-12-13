
using TMPro;
using UnityEngine;

public class BirdWeaponHandler : MonoBehaviour
{
    public GameObject normalBullet;
    public GameObject eggsPrefab;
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

    public float catTailXOffset;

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

        GameObject newEgg1 = Instantiate(eggsPrefab);
        newEgg1.transform.position = transform.position;
        newEgg1.transform.rotation = transform.rotation;
        newEgg1.tag = "Egg Copy 1";
        newEgg1.transform.Rotate(0.0f, 0.0f, 45.0f);
        Destroy(newEgg1, 5);
        GameObject newEgg2 = Instantiate(eggsPrefab);
        newEgg2.transform.position = transform.position;
        newEgg2.transform.rotation = transform.rotation;
        newEgg2.tag = "Egg Copy 2";
        newEgg2.transform.Rotate(0.0f, 0.0f, 30.0f);
        Destroy(newEgg2, 5);
        GameObject newEgg3 = Instantiate(eggsPrefab);
        newEgg3.transform.position = transform.position;
        newEgg3.transform.rotation = transform.rotation;
        newEgg3.tag = "Egg Copy 3";
        newEgg3.transform.Rotate(0.0f, 0.0f, 0.0f);
        Destroy(newEgg3, 5);
        GameObject newEgg4 = Instantiate(eggsPrefab);
        newEgg4.transform.position = transform.position;
        newEgg4.transform.rotation = transform.rotation;
        newEgg4.tag = "Egg Copy 4";
        newEgg4.transform.Rotate(0.0f, 0.0f, -30.0f);
        Destroy(newEgg4, 5);
        GameObject newEgg5 = Instantiate(eggsPrefab);
        newEgg5.transform.position = transform.position;
        newEgg5.transform.rotation = transform.rotation;
        newEgg5.tag = "Egg Copy 5";
        newEgg5.transform.Rotate(0.0f, 0.0f, -45.0f);
        Destroy(newEgg5, 5);
        
    }

    void SpawnCattail()
    {
        Vector3 spawnPosition = new Vector3(transform.position.x + catTailXOffset, transform.position.y, transform.position.z);

        GameObject newCattail = Instantiate(cattailPrefab, spawnPosition, transform.rotation, transform);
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
