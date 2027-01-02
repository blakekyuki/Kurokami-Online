
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHealthUI : MonoBehaviour
{
    [Header("Enemy Reference")]
    public Enemy enemy;

    [Header("Health UI")]
    public Slider healthBar;
    public TMP_Text healthText;

    void Start()
    {
        if (enemy == null)
            enemy = GetComponentInParent<Enemy>();

        RefreshHealth();
    }

    void LateUpdate()
    {
        RefreshHealth();
    }

    void RefreshHealth()
    {
        if (enemy == null)
            return;

        int currentHealth = enemy.CurrentHealth;
        int maxHealth = enemy.maxHealth;

        if (healthBar != null)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text =
                currentHealth + " / " +
                maxHealth + " HP";
        }
    }
}
