using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData item;
    public int amount = 1;

    public void Setup(ItemData data, int qty)
    {
        item = data;
        amount = qty;
        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null && data.icon != null) sr.sprite = data.icon;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        var inv = other.GetComponent<Inventory>();
        if (inv != null && inv.AddItem(item, amount))
            Destroy(gameObject);
    }
}
