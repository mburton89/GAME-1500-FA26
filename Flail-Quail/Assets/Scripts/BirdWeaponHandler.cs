
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("Power-Up Settings")]
    public float powerUpDuration = 5f;
    public float fireRate = 0.1f;
    public float catTailXOffset;

    private float powerUpEndTime;
    private float NextFireTime;

    public Image ammoIconImage;

    public Sprite normalAmmoSprite;
    public Sprite machineGunAmmoSprite;
    public Sprite cattailAmmoSprite;
    public Sprite eggSpreadshotAmmoSprite;
    public Sprite breadAmmoSprite;

    public enum AmmoType
    {
        Normal,
        MachineGun,
        CatTail,
        EggSpreadShot,
        Bread
    }

    public AmmoType activeAmmoType = AmmoType.Normal;

    void Start()
    {
        UpdateAmmoUI();
    }

    void Update()
    {
        // Check if power-up has expired
        if (activeAmmoType != AmmoType.Normal && Time.time >= powerUpEndTime)
        {
            activeAmmoType = AmmoType.Normal;
            UpdateAmmoUI();
        }

        // Shoot active ammo type
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Space))
        {
            if (activeAmmoType == AmmoType.MachineGun)
            {
                ShootMachineGun();
            }
            else
            {
                Shoot();
            }
        }

        // Machine gun continuous firing
        if (activeAmmoType == AmmoType.MachineGun && (Input.GetMouseButton(1) || Input.GetKey(KeyCode.Space)))
        {
            ShootMachineGun();
        }

        // TESTING WEAPONS
        if (Input.GetKeyDown(KeyCode.Alpha1))
            ActivatePowerUp(AmmoType.Normal);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            ActivatePowerUp(AmmoType.MachineGun);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            ActivatePowerUp(AmmoType.EggSpreadShot);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            ActivatePowerUp(AmmoType.Bread);

        if (Input.GetKeyDown(KeyCode.Alpha5))
            ActivatePowerUp(AmmoType.CatTail);
    }

    // Activate a power-up
    void ActivatePowerUp(AmmoType newAmmoType)
    {
        activeAmmoType = newAmmoType;
        powerUpEndTime = Time.time + powerUpDuration;

        UpdateAmmoUI();
    }

    // Handle collected power-ups
    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Ammo":
                AddAmmo(10);
                Destroy(collision.gameObject);
                SoundManager.instance.powerupCrunch.Play();
                break;

            case "Cattail Power-Up":
                ActivatePowerUp(AmmoType.CatTail);
                Destroy(collision.gameObject);
                SoundManager.instance.powerupCrunch.Play();
                break;

            case "Bread Power-Up":
                ActivatePowerUp(AmmoType.Bread);
                Destroy(collision.gameObject);
                SoundManager.instance.powerupCrunch.Play();
                break;

            case "Eggs Power-Up":
                ActivatePowerUp(AmmoType.EggSpreadShot);
                Destroy(collision.gameObject);
                SoundManager.instance.powerupCrunch.Play();
                break;

            case "Seeds Power-Up":
                ActivatePowerUp(AmmoType.MachineGun);
                Destroy(collision.gameObject);
                SoundManager.instance.powerupCrunch.Play();
                break;
        }


    }

    // Shoot currently active ammo
    void Shoot()
    {
        switch (activeAmmoType)
        {
            case AmmoType.Normal:
                if (CurrentAmmo > 0)
                {
                    spawnEgg();
                    CurrentAmmo--;
                }
                break;

            case AmmoType.CatTail:
                SpawnCattail();
                break;

            case AmmoType.EggSpreadShot:
                SpawnEggSpreadShot();
                break;

            case AmmoType.Bread:
                SpawnBread();
                break;
        }

        UpdateAmmoUI();

        SoundManager.instance.birdShoot.Play();
    }

    // Machine gun firing
    void ShootMachineGun()
    {
        if (Time.time >= NextFireTime)
        {
            Instantiate(seedPrefab, transform.position, Quaternion.identity);
            NextFireTime = Time.time + fireRate;
            SoundManager.instance.birdShoot.Play();
        }
    }

    void SpawnEggSpreadShot()
    {
        float[] angles = { 45f, 30f, 0f, -30f, -45f };

        for (int i = 0; i < angles.Length; i++)
        {
            GameObject newEgg = Instantiate(eggsPrefab, transform.position, transform.rotation);
            newEgg.tag = "Egg Copy " + (i + 1);
            newEgg.transform.Rotate(0f, 0f, angles[i]);
            Destroy(newEgg, 5f);
        }
    }

    void SpawnCattail()
    {
        Vector3 spawnPosition = new Vector3(
            transform.position.x + catTailXOffset,
            transform.position.y,
            transform.position.z
        );

        GameObject newCattail = Instantiate(
            cattailPrefab,
            spawnPosition,
            transform.rotation,
            transform
        );

        Destroy(newCattail, 0.75f);
    }

    void SpawnBread()
    {
        GameObject newBread = Instantiate(
            breadPrefab,
            transform.position,
            transform.rotation
        );

        Destroy(newBread, 5f);
    }

    void spawnEgg()
    {
        Instantiate(normalBullet, transform.position, Quaternion.identity);
    }

    void UpdateAmmoIcon()
    {
        if (ammoIconImage == null)
            return;

        switch (activeAmmoType)
        {
            case AmmoType.Normal:
                ammoIconImage.sprite = normalAmmoSprite;
                break;

            case AmmoType.MachineGun:
                ammoIconImage.sprite = machineGunAmmoSprite;
                break;

            case AmmoType.CatTail:
                ammoIconImage.sprite = cattailAmmoSprite;
                break;

            case AmmoType.EggSpreadShot:
                ammoIconImage.sprite = eggSpreadshotAmmoSprite;
                break;

            case AmmoType.Bread:
                ammoIconImage.sprite = breadAmmoSprite;
                break;
        }
    }

    void UpdateAmmoUI()
    {
        UpdateAmmoIcon();

        if (numBullet == null)
            return;

        if (activeAmmoType != AmmoType.Normal)
        {
            float timeLeft = Mathf.Max(0, powerUpEndTime - Time.time);
            numBullet.text = activeAmmoType + ": " + timeLeft.ToString("F1") + "s";
        }
        else
        {
            numBullet.text = "Ammo: " + CurrentAmmo;
        }
    }

    public void AddAmmo(int amount)
    {
        CurrentAmmo += amount;
        CurrentAmmo = Mathf.Min(CurrentAmmo, MaxAmmo);
        UpdateAmmoUI();
    }
}
