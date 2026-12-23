using UnityEngine;

public class InventoryTest : MonoBehaviour
{
    public ItemData testItem;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
            GetComponent<Inventory>().AddItem(testItem, 1);
    }
}
