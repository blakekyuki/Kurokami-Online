
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public Transform slotParent;
    public GameObject slotPrefab;

    [Header("Optional Slot Counter")]
    public TMP_Text slotCounter;

    private List<GameObject> generatedSlots =
        new List<GameObject>();

    void OnEnable()
    {
        if (inventory == null)
            return;

        inventory.OnInventoryChanged += Refresh;

        Refresh();
    }

    void OnDisable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged -= Refresh;
    }

    public void Refresh()
    {
        if (slotPrefab == null ||
            slotParent == null ||
            inventory == null)
            return;

        foreach (var oldSlot in generatedSlots)
        {
            if (oldSlot != null)
            {
                oldSlot.SetActive(false);
                Destroy(oldSlot);
            }
        }

        generatedSlots.Clear();

        for (int i = 0; i < inventory.maxSlots; i++)
        {
            var go = Instantiate(slotPrefab, slotParent);

            go.SetActive(true);

            generatedSlots.Add(go);

            var iconTf = go.transform.Find("icon");

            Image icon = iconTf != null
                ? iconTf.GetComponent<Image>()
                : null;

            TMP_Text count =
                go.GetComponentInChildren<TMP_Text>(true);

            bool hasItem =
                i < inventory.slots.Count &&
                inventory.slots[i].item != null;

            if (icon != null)
            {
                icon.enabled = hasItem;

                icon.sprite = hasItem
                    ? inventory.slots[i].item.icon
                    : null;
            }

            if (count != null)
            {
                count.gameObject.SetActive(hasItem);

                count.text = hasItem
                    ? inventory.slots[i].amount.ToString()
                    : "";
            }
        }

        if (slotCounter != null)
        {
            slotCounter.text =
                "Slots used: " +
                inventory.slots.Count +
                " / " +
                inventory.maxSlots;
        }
    }
}
