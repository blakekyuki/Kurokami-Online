using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData item;
    public int amount = 1;
    public float pickupRadius = 1.2f;
    public float magnetRadius = 3f;
    public float magnetSpeed = 6f;

    Transform player;
    Inventory inventory;

    public void Setup(ItemData data, int qty)
    {
        item = data;
        amount = qty;

        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null && data.icon != null) sr.sprite = data.icon;
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            inventory = p.GetComponent<Inventory>();
        }
    }

    void Update()
    {
        if (player == null || inventory == null || item == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= magnetRadius)
            transform.position = Vector3.MoveTowards(transform.position, player.position + Vector3.up * 0.5f, magnetSpeed * Time.deltaTime);

        if (dist <= pickupRadius && inventory.AddItem(item, amount))
            Destroy(gameObject);
    }
}