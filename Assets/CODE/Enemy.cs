using System;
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

    public int health = 50;
    public LootEntry[] lootTable;
    public GameObject pickupPrefab; // prefab with ItemPickup + Collider2D/3D (Is Trigger)

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0) Die();
    }

    void Die()
    {
        foreach (var loot in lootTable)
        {
            if (UnityEngine.Random.value > loot.dropChance) continue;

            int amount = UnityEngine.Random.Range(loot.minAmount, loot.maxAmount + 1);
            Vector3 offset = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), 0.5f, UnityEngine.Random.Range(-0.5f, 0.5f));
            var go = Instantiate(pickupPrefab, transform.position + offset, Quaternion.identity);
            go.GetComponent<ItemPickup>().Setup(loot.item, amount);
        }
        Destroy(gameObject);
    }
}
