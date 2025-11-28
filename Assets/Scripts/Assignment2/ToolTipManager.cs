using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ToolTipManager : MonoBehaviour
{
    public static ToolTipManager Instance;

    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TextMeshProUGUI tooltipText;
    [SerializeField] private RectTransform tooltipRect;

    private const float TOOLTIP_OFFSET = 10f;

    private void Awake()
    {
        Instance = this;
        HideTooltip();
    }

  
    public void ShowTooltip(Item item)
    {
        if (item == null) return;

        string tooltipContent = $"<b>{item.Name}</b>\n";

        if (!string.IsNullOrEmpty(item.description))
        {
            tooltipContent += $"\n{item.description}\n";
        }

        if (item.damage > 0)
        {
            tooltipContent += $"\nDamage: {item.damage}";
        }

        if (item.weight > 0)
        {
            tooltipContent += $"\nWeight: {item.weight}";
        }

        if (!string.IsNullOrEmpty(item.rarity))
        {
            tooltipContent += $"\nRarity: {item.rarity}";
        }

        tooltipText.text = tooltipContent;
        tooltipPanel.SetActive(true);

        Canvas.ForceUpdateCanvases();

        

    }

    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }
}
