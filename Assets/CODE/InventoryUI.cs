using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public Transform slotParent;
    public GameObject slotPrefab;

    void OnEnable()
    {
        if (inventory == null) return;
        inventory.OnInventoryChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (inventory != null) inventory.OnInventoryChanged -= Refresh;
    }

    void Refresh()
    {
        foreach (Transform child in slotParent)
        {
            if (child.gameObject != slotPrefab)
                Destroy(child.gameObject);
        }

        foreach (var slot in inventory.slots)
        {
            var go = Instantiate(slotPrefab, slotParent);
            var icon = go.transform.Find("icon")?.GetComponent<Image>();
            var count = go.transform.Find("icon/Count")?.GetComponent<TextMeshProUGUI>();

            if (icon != null) icon.sprite = slot.item.icon;
            if (count != null) count.text = slot.amount > 1 ? slot.amount.ToString() : "";
            if (slotPrefab == null || slotParent == null) return;
        }
    }
}
