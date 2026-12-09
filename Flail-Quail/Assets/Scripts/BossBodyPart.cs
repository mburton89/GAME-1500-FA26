using UnityEngine;

public class BossBodyPart : MonoBehaviour
{
    public int DamageToGiveBoss;

    Boss activeBoss;

    private void Awake()
    {
        activeBoss = GetComponentInParent<Boss>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        activeBoss.HandleTakingDamage(DamageToGiveBoss);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        activeBoss.HandleTakingDamage(DamageToGiveBoss);
    }
}
