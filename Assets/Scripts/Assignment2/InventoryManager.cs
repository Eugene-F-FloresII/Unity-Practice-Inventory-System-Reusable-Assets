using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryManager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static InventoryManager Instance;


    [Header("References")]
    [SerializeField] Transform InventorySlots;
    [SerializeField] GameObject SlotsPrefab;
    [SerializeField] GameObject Inventory;
    [SerializeField] GameObject itemPrefab;
    [SerializeField] GameObject PauseMenu;
    [SerializeField] Camera cam;
    

    [Header("Preferences")]
    [SerializeField] GameObject[] slots = new GameObject[16];
    [SerializeField] int numberOfInventorySlots = 16;


    GameObject draggedObject;
    GameObject LastItemSlot;

    private bool isInventoryopened = true;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        for (int i = 0; i < numberOfInventorySlots; i++)
        {
            GameObject slot = Instantiate(SlotsPrefab, InventorySlots);
            slots[i] = slot;
        }

    }

    void Update()
    {
        Inventory.SetActive(isInventoryopened);

        if (draggedObject != null)
        {
            draggedObject.transform.position = Input.mousePosition;
        }

        if (Inventory.activeInHierarchy || PauseMenu.activeInHierarchy)
        {
            PlayerMovement.Instance.canMove = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            PlayerMovement.Instance.canMove = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if(Input.GetKeyDown(KeyCode.Tab))
        {
            if (isInventoryopened)
            {
                isInventoryopened = false;
            }
            else
            {
                isInventoryopened = true;
            }
        }
        
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {

            GameObject clickedObject = eventData.pointerCurrentRaycast.gameObject;
            InventorySlots slot = clickedObject.GetComponent<InventorySlots>();

            if (slot != null && slot.heldItem != null)
            {
                draggedObject = slot.heldItem;
                slot.heldItem = null;
                LastItemSlot = clickedObject;
 
            }
            Debug.Log(eventData.pointerCurrentRaycast.gameObject);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (draggedObject != null && eventData.button == PointerEventData.InputButton.Left)
        {
            bool itemPlaced = false;

            if (eventData.pointerCurrentRaycast.gameObject != null)
            {
                GameObject clickedObject = eventData.pointerCurrentRaycast.gameObject;
                InventorySlots slot = clickedObject.GetComponent<InventorySlots>();

                if (clickedObject.name == "Dropitem")
                {
                    if (cam == null)
                    {
                        cam = Camera.main;
                    }

                    Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
                    Vector3 dropPosition = ray.GetPoint(3);

                    GameObject newItem = Instantiate(
                        draggedObject.GetComponent<InventoryItem>().itemScriptableObject.prefab,
                        dropPosition,
                        Quaternion.identity
                    );

                    newItem.GetComponent<Weapon>().itemScriptableObject = draggedObject.GetComponent<InventoryItem>().itemScriptableObject;

                    LastItemSlot.GetComponent<InventorySlots>().heldItem = null;
                    Destroy(draggedObject);

                    itemPlaced = true;
                }
                else if (slot != null && slot.heldItem == null)
                {
                    slot.SetHeldItem(draggedObject);
                    itemPlaced = true;
                }
                else if (slot != null && slot.heldItem != null)
                {
                    LastItemSlot.GetComponent<InventorySlots>().SetHeldItem(slot.heldItem);
                    slot.SetHeldItem(draggedObject);
                    itemPlaced = true;
                }
                else if (clickedObject.GetComponent<EquipmentSlot>() != null)
                {
                    EquipmentSlot equipSlot = clickedObject.GetComponent<EquipmentSlot>();

                    if (equipSlot.equippedItem != null)
                    {
                        LastItemSlot.GetComponent<InventorySlots>().SetHeldItem(equipSlot.equippedItem);
                        equipSlot.ClearSlot();
                        EquipmentManager.Instance.UnequipItem(equipSlot.slotType);
                    }

                    equipSlot.SetEquippedItem(draggedObject);
                    itemPlaced = true;
                }
            }

            if (!itemPlaced)
            {
                if (LastItemSlot != null)
                {
                    LastItemSlot.GetComponent<InventorySlots>().SetHeldItem(draggedObject);
                }
            }

            draggedObject = null;
        }
    }

    public void ItemPicked(GameObject pickedItem)
    {
        GameObject emptySlot = null;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;

            InventorySlots slot = slots[i].GetComponent<InventorySlots>();

            if (slot != null && slot.heldItem == null)
            {
                emptySlot = slots[i];
                break;
            }
        }

        if (emptySlot != null)
        {
            Transform itemsContainer = emptySlot.transform.parent.parent.Find("Items");

            if (itemsContainer != null)
            {
                GameObject newItem = Instantiate(itemPrefab, itemsContainer);

                RectTransform newItemRect = newItem.GetComponent<RectTransform>();
                newItemRect.localScale = Vector3.one;
                newItemRect.localRotation = Quaternion.identity;

                newItem.GetComponent<InventoryItem>().itemScriptableObject = pickedItem.GetComponent<Weapon>().itemScriptableObject;

                Canvas.ForceUpdateCanvases();

                emptySlot.GetComponent<InventorySlots>().SetHeldItem(newItem);

                Destroy(pickedItem);
            }
            else
            {
                Debug.LogError("Items container not found!");
            }
        }
        else
        {
            Debug.LogWarning("No empty slot available!");
        }

    }

    public void OnSaveButtonClicked()
    {
        if (InventorySaveSystem.Instance != null)
        {
            InventorySaveSystem.Instance.SaveInventory();
        }
    }

    public void OnLoadButtonClicked()
    {
        if (InventorySaveSystem.Instance != null)
        {
            InventorySaveSystem.Instance.LoadInventory();
        }
    }

    public void OnDeleteSaveButtonClicked()
    {
        if (InventorySaveSystem.Instance != null)
        {
            InventorySaveSystem.Instance.DeleteSaveData();
        }
    }
}
