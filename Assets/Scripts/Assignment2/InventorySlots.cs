using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlots : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject heldItem;

    public void SetHeldItem(GameObject item)
    {
        heldItem = item;

        RectTransform itemRect = item.GetComponent<RectTransform>();
        RectTransform slotRect = GetComponent<RectTransform>();

        if (itemRect != null && slotRect != null)
        {
            Canvas.ForceUpdateCanvases();
            itemRect.position = slotRect.position;
            itemRect.localScale = Vector3.one;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (heldItem != null)
        {
            InventoryItem invItem = heldItem.GetComponent<InventoryItem>();
            if (invItem != null && invItem.itemScriptableObject != null)
            {
                ToolTipManager.Instance.ShowTooltip(invItem.itemScriptableObject);
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ToolTipManager.Instance.HideTooltip();
    }
}
