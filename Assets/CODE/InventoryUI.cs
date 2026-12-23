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
        if (slotPrefab == null || slotParent == null || inventory == null) return;

        foreach (Transform child in slotParent)
        {
            if (child.gameObject != slotPrefab)
                Destroy(child.gameObject);
        }

        foreach (var slot in inventory.slots)
        {
            var go = Instantiate(slotPrefab, slotParent);
            go.SetActive(true);

            var iconTf = go.transform.Find("icon");
            var icon = iconTf != null ? iconTf.GetComponent<Image>() : go.GetComponentInChildren<Image>(true);
            var count = go.GetComponentInChildren<TMP_Text>(true);

            if (icon != null) icon.sprite = slot.item.icon;
            if (count != null)
            {
                count.gameObject.SetActive(true);
                count.text = slot.amount.ToString();
            }
        }
    }
}
