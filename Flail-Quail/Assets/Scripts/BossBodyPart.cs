using System.Collections;
using UnityEngine;

public class BossBodyPart : MonoBehaviour
{
    public int DamageToGiveBoss;

    Boss activeBoss;

    public GameObject objectToFlashWhite;
    bool isFlashingWhite;

    private void Awake()
    {
        activeBoss = GetComponentInParent<Boss>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.GetComponent<GiveDamage>())
        {
            activeBoss.HandleTakingDamage(DamageToGiveBoss);
            int extraDamage = collision.gameObject.GetComponent<GiveDamage>().extraDamageToGive;
            activeBoss.HandleTakingDamage(extraDamage);


            if (!isFlashingWhite)
            {
                StartCoroutine(FlashWhite());
            }

            Destroy(collision.gameObject);

        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.GetComponent<GiveDamage>())
        {
            activeBoss.HandleTakingDamage(DamageToGiveBoss);
            int extraDamage = collision.gameObject.GetComponent<GiveDamage>().extraDamageToGive;
            activeBoss.HandleTakingDamage(extraDamage);

            if (!isFlashingWhite)
            {
                StartCoroutine(FlashWhite());
            }

            Destroy(collision.gameObject);
        }


    }

    IEnumerator FlashWhite()
    {
        isFlashingWhite = true;
        objectToFlashWhite.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        objectToFlashWhite.SetActive(false);
        isFlashingWhite = false;
    }
}
