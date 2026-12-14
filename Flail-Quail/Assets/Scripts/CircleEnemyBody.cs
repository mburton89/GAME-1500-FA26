using System.Collections;
using UnityEngine;

public class CircleEnemyBody : MonoBehaviour
{
    public CirclePathEnemy cpe;

    public Material whiteFlashMaterial;

    public SpriteRenderer spriteRenderer;
    private Material originalMaterial;

    public float flashDuration = 0.1f;

    void Start()
    {
        originalMaterial = spriteRenderer.material;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<GiveDamage>())
        {
            cpe.health -= collision.GetComponent<GiveDamage>().extraDamageToGive + 1;
            Destroy(collision.gameObject);

            // Flash white
            StopCoroutine(nameof(FlashWhite));
            StartCoroutine(FlashWhite());
        }
    }

    IEnumerator FlashWhite()
    {
        spriteRenderer.material = whiteFlashMaterial;

        yield return new WaitForSeconds(flashDuration);

        spriteRenderer.material = originalMaterial;
    }
}
