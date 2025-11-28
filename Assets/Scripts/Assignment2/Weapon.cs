using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] Item itemScriptable;
    [SerializeField] TextMeshProUGUI displayText;
    public Item itemScriptableObject;

    private Outline outlineComp;
    private bool isBeingDisplayed = false;

    private void Start()
    {
        if (displayText != null)
        {
            displayText.gameObject.SetActive(false);
        }

        outlineComp = GetComponent<Outline>();
        if (outlineComp != null)
        {
            outlineComp.enabled = false;
        }

        if (itemScriptable == null && itemScriptableObject != null)
        {
            itemScriptable = itemScriptableObject;
        }
    }

    private void Update()
    {
        if (!isBeingDisplayed)
        {
            if (displayText != null)
            {
                displayText.gameObject.SetActive(false);
            }

            if (outlineComp != null)
            {
                outlineComp.enabled = false;
            }
        }

        isBeingDisplayed = false;
    }

    #region Weapon Interactions
    public void OnInteract()
    {
        InventoryManager.Instance.ItemPicked(gameObject);
    }

    public void OnDisplay()
    {
        Item itemToDisplay = itemScriptable != null ? itemScriptable : itemScriptableObject;

        if (itemToDisplay != null && displayText != null)
        {
            displayText.text = itemToDisplay.Name;
            displayText.gameObject.SetActive(true);
        }

        if (outlineComp != null)
        {
            outlineComp.enabled = true;
        }

        isBeingDisplayed = true;
    }
    #endregion
}
