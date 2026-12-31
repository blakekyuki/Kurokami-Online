
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    public PlayerBlock playerBlock;

    [Header("Health UI")]
    public Slider healthBar;
    public TMP_Text healthText;

    public bool IsDead { get; private set; }

    void Awake()
    {
        currentHealth = maxHealth;

        if (playerBlock == null)
            playerBlock = GetComponent<PlayerBlock>();

        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (IsDead || damage <= 0)
            return;

        if (playerBlock != null)
        {
            damage = playerBlock.CalculateDamage(damage);
        }

        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        UpdateHealthUI();

        Debug.Log("Player took " + damage + " damage.");

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        currentHealth = Mathf.Min(
            maxHealth, currentHealth + amount
        );

        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text =
                currentHealth + " / " + maxHealth + " HP";
        }
    }

    void Die()
    {
        IsDead = true;

        PlayerController controller =
            GetComponent<PlayerController>();

        if (controller != null)
            controller.enabled = false;

        if (playerBlock != null)
        {
            playerBlock.StopBlock();
            playerBlock.enabled = false;
        }

        Debug.Log("Player defeated!");
    }
}
