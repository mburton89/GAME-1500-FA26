using UnityEngine;

public class PizzaJoeAnimation : MonoBehaviour
{
    public GameObject head;
    public float timer;
    public float timerFlip = 1;
    public float startHeadYPosition;

    [Header("Animation Settings")]
    public float timerReset = 2f;
    public float bobDistance = 0.05f;
    public float bobSpeed = 1f;

    void Start()
    {
        startHeadYPosition = head.transform.position.y;
    }

    void Update()
    {
        timer -= Time.deltaTime * bobSpeed;

        if (timer <= -timerReset)
        {
            timer = timerReset;
            timerFlip *= -1;
        }

        head.transform.position = new Vector2(head.transform.position.x,startHeadYPosition + (timer * bobDistance * timerFlip));
    }
}