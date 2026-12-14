using UnityEngine;

public class Boss : MonoBehaviour
{
    public int TotalHeatlh;

    public HealthBar bossHealthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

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
    }

    public void HandleTakingDamage(int DamageToTake)
    {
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
