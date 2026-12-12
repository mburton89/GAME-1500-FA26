using System.Threading;
using UnityEngine;

public class PizzaJoeAnimation : MonoBehaviour
{
    public GameObject head;
    public float timer;
    public float timerFlip;
    public float startHeadYPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = 2;
        timerFlip = 1;
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= -2)
        {
            timer = 2;
            timerFlip *= -1;
        }

        head.transform.position = new Vector2(head.transform.position.x, startHeadYPosition + (timer * .25f * timerFlip));
    }
}
