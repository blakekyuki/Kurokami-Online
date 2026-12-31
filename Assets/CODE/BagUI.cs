
using UnityEngine;

public class BagUI : MonoBehaviour
{
    public GameObject bagPanel;

    public KeyCode bagKey = KeyCode.B;

    public PlayerBlock playerBlock;

    public bool IsOpen
    {
        get
        {
            return bagPanel != null &&
                   bagPanel.activeSelf;
        }
    }

    void Start()
    {
        CloseBag();
    }

    void Update()
    {
        if (Input.GetKeyDown(bagKey))
            ToggleBag();

        if (Input.GetKeyDown(KeyCode.Escape) && IsOpen)
            CloseBag();
    }

    public void ToggleBag()
    {
        if (IsOpen)
            CloseBag();
        else
            OpenBag();
    }

    public void OpenBag()
    {
        if (bagPanel == null)
            return;

        if (playerBlock != null)
            playerBlock.StopBlock();

        bagPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseBag()
    {
        if (bagPanel != null)
            bagPanel.SetActive(false);
    }
}
