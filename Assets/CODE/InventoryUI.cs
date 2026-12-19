using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public Transform slotParent;   // Panel with Grid Layout Group
    public GameObject slotPrefab;

    void OnEnable()
    {
        inventory.OnInventoryChanged += Refresh;
        Refresh();
    }

    void OnDisable() => inventory.OnInventoryChanged -= Refresh;

    void Refresh()
    {
        foreach (Transform child in slotParent) Destroy(child.gameObject);

        foreach (var slot in inventory.slots)
        {
            var go = Instantiate(slotPrefab, slotParent);
            go.transform.Find("Icon").GetComponent<Image>().sprite = slot.item.icon;
            var count = go.transform.Find("Count").GetComponent<TextMeshProUGUI>();
            count.text = slot.amount > 1 ? slot.amount.ToString() : "";
        }
    }
}
