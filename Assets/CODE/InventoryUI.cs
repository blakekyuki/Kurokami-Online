using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public Image[] slotIcons;          // your existing slot icon images
    public TextMeshProUGUI[] slotCounts; // your existing count texts (optional)

    void OnEnable()
    {
        inventory.OnInventoryChanged += Refresh;
        Refresh();
    }

    void OnDisable() => inventory.OnInventoryChanged -= Refresh;

    void Refresh()
    {
        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (i < inventory.slots.Count)
            {
                var slot = inventory.slots[i];
                slotIcons[i].sprite = slot.item.icon;
                slotIcons[i].enabled = true;
                if (i < slotCounts.Length)
                    slotCounts[i].text = slot.amount > 1 ? slot.amount.ToString() : "";
            }
            else
            {
                slotIcons[i].enabled = false;
                if (i < slotCounts.Length) slotCounts[i].text = "";
            }
        }
    }
}
