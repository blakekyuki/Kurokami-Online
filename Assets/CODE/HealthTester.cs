
using UnityEngine;

public class HealthTester : MonoBehaviour
{
    public PlayerHealth playerHealth;

    public int testDamage = 20;
    public int testHealing = 10;

    void Start()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (playerHealth == null)
            return;

        // Press H to take damage.
        if (Input.GetKeyDown(KeyCode.H))
        {
            playerHealth.TakeDamage(testDamage);
        }

        // Press J to heal.
        if (Input.GetKeyDown(KeyCode.J))
        {
            playerHealth.Heal(testHealing);
        }
    }
}
