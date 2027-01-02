using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Serializable]
    public class LootEntry
    {
        public ItemData item;
        public int minAmount = 1;
        public int maxAmount = 1;
        [Range(0f, 1f)] public float dropChance = 1f;
    }

    public int maxHealth = 50;
    public LootEntry[] lootTable;
    public GameObject pickupPrefab;

    int health;
    bool dead;
    Renderer rend;
    Color originalColor;

    public int CurrentHealth => Mathf.Max(0, health);

    void Awake()
    {
        health = maxHealth;
        rend = GetComponentInChildren<Renderer>();
        if (rend != null) originalColor = rend.material.color;
    }

    public void TakeDamage(int dmg)
    {
        if (dead) return;

        health -= dmg;
        if (rend != null) StartCoroutine(Flash());

        if (health <= 0) Die();
    }

    IEnumerator Flash()
    {
        rend.material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        if (rend != null) rend.material.color = originalColor;
    }
    void Die()
    {
        dead = true;

        if (pickupPrefab == null)
        {
            Debug.LogError("Enemy has no Pickup Prefab assigned.", this);
            Destroy(gameObject);
            return;
        }

        foreach (var loot in lootTable)
        {
            if (loot.item == null) continue;
            if (UnityEngine.Random.value > loot.dropChance) continue;

            int amount = UnityEngine.Random.Range(loot.minAmount, loot.maxAmount + 1);
            Vector3 offset = new Vector3(UnityEngine.Random.Range(-0.8f, 0.8f), 0.5f, UnityEngine.Random.Range(-0.8f, 0.8f));

            var go = Instantiate(pickupPrefab, transform.position + offset, Quaternion.identity);
            var pickup = go.GetComponent<ItemPickup>();
            if (pickup != null) pickup.Setup(loot.item, amount);
            else Debug.LogError("Pickup Prefab is missing the ItemPickup script.", go);
        }

        Destroy(gameObject);
    }

}