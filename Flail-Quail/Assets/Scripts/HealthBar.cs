using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private Slider healthBar;

    private int currentHealth;

    public Color fullHeatlh;
    public Color midHeatlh;
    public Color lowHeatlh;

    public Image healthIndictor;


    private void Start()
    {
        currentHealth = maxHealth;
        healthBar.minValue = 0;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        healthBar.value = currentHealth;

        float healthPercentage = (float)currentHealth / (float)maxHealth;

        Debug.Log("healthPercentage " + healthPercentage);

        if (healthPercentage > .66f)
        {
            healthIndictor.color = fullHeatlh;
        }
        else if (healthPercentage >= .33f)
        {
            healthIndictor.color = midHeatlh;
        }
        else
        {
            healthIndictor.color = lowHeatlh;
        }
    }

    [ContextMenu("Test Damage")]
    private void TestDamage()
    {
        TakeDamage(20);
    }
}