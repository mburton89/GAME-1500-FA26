using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioSource birdOuch1;
    public AudioSource birdOuch2;
    public AudioSource birdOuch3;
    public AudioSource birdOuch4;
    public AudioSource birdOuch5;
    public AudioSource birdOuch6;
    public AudioSource birdOuch7;
    public AudioSource birdFlap;
    public AudioSource birdShoot;
    public AudioSource powerupCrunch;
    public AudioSource birdSlam;
    public AudioSource pizzaJoeIntro1;
    public AudioSource pizzaJoeIntro2;
    public AudioSource pizzaJoeAttack1;
    public AudioSource pizzaJoeAttack2;
    public AudioSource pizzaJoeAttack3;
    public AudioSource pizzaJoeHurt1;
    public AudioSource pizzaJoeHurt2;
    public AudioSource pizzaJoeHurt3;
    public AudioSource pizzaJoeHurt4;
    public AudioSource pizzaJoeBanter;
    public AudioSource enemyDie;
    public AudioSource enemySpawn;
    public AudioSource pizzaJoeNarration;
    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
