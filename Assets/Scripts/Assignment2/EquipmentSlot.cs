using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum SlotType
    {
        Weapon,
        Armor,
        Helmet,
        Boots
    }

    [Header("Slot Configuration")]
    public SlotType slotType;
    public GameObject equippedItem;

    public void SetEquippedItem(GameObject item)
    {
        if (item == null) return;

        InventoryItem invItem = item.GetComponent<InventoryItem>();
        if (invItem == null || invItem.itemScriptableObject == null) return;

        if (equippedItem != null)
        {
            EquipmentManager.Instance.UnequipItem(slotType);
        }

        equippedItem = item;

        RectTransform itemRect = item.GetComponent<RectTransform>();
        RectTransform slotRect = GetComponent<RectTransform>();

        if (itemRect != null && slotRect != null)
        {
            Canvas.ForceUpdateCanvases();
            itemRect.position = slotRect.position;
            itemRect.localScale = Vector3.one;
        }

        EquipmentManager.Instance.EquipItem(invItem.itemScriptableObject, slotType);
    }

    public void ClearSlot()
    {
        equippedItem = null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (equippedItem != null)
        {
            InventoryItem invItem = equippedItem.GetComponent<InventoryItem>();
            if (invItem != null && invItem.itemScriptableObject != null)
            {
                if (ToolTipManager.Instance != null)
                {
                    ToolTipManager.Instance.ShowTooltip(invItem.itemScriptableObject);
                }
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ToolTipManager.Instance != null)
        {
            ToolTipManager.Instance.HideTooltip();
        }
    }
}
