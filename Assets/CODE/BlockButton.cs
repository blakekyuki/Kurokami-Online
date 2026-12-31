
using UnityEngine;
using UnityEngine.EventSystems;

public class BlockButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    public PlayerBlock playerBlock;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (playerBlock != null)
            playerBlock.StartBlock();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (playerBlock != null)
            playerBlock.StopBlock();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (playerBlock != null)
            playerBlock.StopBlock();
    }

    void OnDisable()
    {
        if (playerBlock != null)
            playerBlock.StopBlock();
    }
}

