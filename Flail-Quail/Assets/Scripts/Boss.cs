using UnityEngine;

public class Boss : MonoBehaviour
{
    public int TotalHeatlh;

    public HealthBar bossHealthBar;
    public GameObject hurtSound1;
    public GameObject hurtSound2;
    public GameObject hurtSound3;
    public GameObject hurtSound4;
    public float soundTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        soundTimer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Alpha1))
        //{
        //    HandleTakingDamage(1);
        //}
        //else if (Input.GetKeyDown(KeyCode.Alpha2))
        //{
        //    HandleTakingDamage(2);
        //}

        if (soundTimer > 0)
        {
            soundTimer -= Time.deltaTime;
        }
        else
        {
            soundTimer = 0;
        }
        
    }


    public void HandleTakingDamage(int DamageToTake)
    {
        int randomNumber = Random.Range(0, 4);

        if (randomNumber == 0 && soundTimer == 0)
        {
            hurtSound1.GetComponent<AudioSource>().Play();
            soundTimer = 8;
        }
        if (randomNumber == 1 && soundTimer == 0)
        {
            hurtSound2.GetComponent<AudioSource>().Play();
            soundTimer = 8;
        }
        if (randomNumber == 2 && soundTimer == 0)
        {
            hurtSound3.GetComponent<AudioSource>().Play();
            soundTimer = 8;
        }
        if (randomNumber == 3 && soundTimer == 0)
        {
            hurtSound4.GetComponent<AudioSource>().Play();
            soundTimer = 8;
        }
        TotalHeatlh -= DamageToTake;
        Debug.Log("health " + TotalHeatlh);
        if (TotalHeatlh <= 0)
        {
            Debug.Log("Boss Dead");
            Destroy(gameObject);
            GameManager.Instance.HandleWin();
        }

        bossHealthBar.TakeDamage(DamageToTake);

    }
}
