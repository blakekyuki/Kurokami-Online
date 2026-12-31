
using UnityEngine;

public class PlayerBlock : MonoBehaviour
{
    [Header("Block Settings")]
    public KeyCode blockKey = KeyCode.F;

    [Range(0f, 1f)]
    public float damageReduction = 0.75f;

    [Range(0f, 1f)]
    public float blockMoveMultiplier = 0.4f;

    public BagUI bagUI;

    bool buttonHeld;

    public bool IsBlocking
    {
        get
        {
            if (bagUI != null && bagUI.IsOpen)
                return false;

            return buttonHeld || Input.GetKey(blockKey);
        }
    }

    public void StartBlock()
    {
        buttonHeld = true;
    }

    public void StopBlock()
    {
        buttonHeld = false;
    }

    public int CalculateDamage(int incomingDamage)
    {
        if (!IsBlocking)
            return incomingDamage;

        return Mathf.RoundToInt(
            incomingDamage * (1f - damageReduction)
        );
    }

    void OnDisable()
    {
        buttonHeld = false;
    }
}
