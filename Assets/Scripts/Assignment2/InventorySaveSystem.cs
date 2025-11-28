using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemSaveData
{
    public string itemName;
    public int slotIndex;
}

[System.Serializable]
public class EquipmentSaveData
{
    public string weaponName;
    public string armorName;
    public string helmetName;
    public string bootsName;
}

[System.Serializable]
public class InventorySaveData
{
    public List<ItemSaveData> items = new List<ItemSaveData>();
    public EquipmentSaveData equipment = new EquipmentSaveData();
}

public class InventorySaveSystem : MonoBehaviour
{
    public static InventorySaveSystem Instance;

    private const string SAVE_KEY = "InventoryData_v1";

    [Header("References")]
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Item[] allItems;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadAllItems();
    }

    private void LoadAllItems()
    {
        allItems = Resources.LoadAll<Item>("ItemScriptableObjects");

        if (allItems.Length == 0)
        {
            Debug.LogError("No items found in Resources/ItemScriptableObjects/. Make sure items are in the correct folder!");
        }
        else
        {
            Debug.Log($"<color=cyan>Loaded {allItems.Length} items from Resources</color>");
            foreach (Item item in allItems)
            {
                Debug.Log($"  - {item.Name}");
            }
        }
    }

    public void SaveInventory()
    {
        if (inventoryManager == null)
        {
            Debug.LogError("InventoryManager reference is missing!");
            return;
        }

        InventorySaveData saveData = new InventorySaveData();

        GameObject[] slots = GetSlotsFromInventoryManager();

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;

            InventorySlots slot = slots[i].GetComponent<InventorySlots>();
            if (slot != null && slot.heldItem != null)
            {
                InventoryItem invItem = slot.heldItem.GetComponent<InventoryItem>();
                if (invItem != null && invItem.itemScriptableObject != null)
                {
                    ItemSaveData itemData = new ItemSaveData
                    {
                        itemName = invItem.itemScriptableObject.Name,
                        slotIndex = i
                    };
                    saveData.items.Add(itemData);
                }
            }
        }

        if (equipmentManager != null)
        {
            Item weapon = equipmentManager.GetEquippedWeapon();
            Item armor = equipmentManager.GetEquippedArmor();
            Item helmet = equipmentManager.GetEquippedHelmet();
            Item boots = equipmentManager.GetEquippedBoots();

            saveData.equipment.weaponName = weapon != null ? weapon.Name : "";
            saveData.equipment.armorName = armor != null ? armor.Name : "";
            saveData.equipment.helmetName = helmet != null ? helmet.Name : "";
            saveData.equipment.bootsName = boots != null ? boots.Name : "";
        }

        string json = JsonUtility.ToJson(saveData, true);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();

        Debug.Log($"<color=green>✓ Inventory Saved! ({saveData.items.Count} items, Equipment: W={saveData.equipment.weaponName}, A={saveData.equipment.armorName})</color>");
    }

    public void LoadInventory()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            Debug.LogWarning("No save data found. Save your inventory first!");
            return;
        }

        if (inventoryManager == null || itemPrefab == null)
        {
            Debug.LogError("Missing references for loading!");
            return;
        }

        ClearCurrentInventory();

        string json = PlayerPrefs.GetString(SAVE_KEY);
        InventorySaveData saveData = JsonUtility.FromJson<InventorySaveData>(json);

        GameObject[] slots = GetSlotsFromInventoryManager();

        foreach (ItemSaveData itemData in saveData.items)
        {
            Item itemScriptable = FindItemByName(itemData.itemName);

            if (itemScriptable != null && itemData.slotIndex < slots.Length && slots[itemData.slotIndex] != null)
            {
                Transform itemsContainer = slots[itemData.slotIndex].transform.parent.parent.Find("Items");

                if (itemsContainer != null)
                {
                    GameObject newItem = Instantiate(itemPrefab, itemsContainer);

                    RectTransform newItemRect = newItem.GetComponent<RectTransform>();
                    newItemRect.localScale = Vector3.one;
                    newItemRect.localRotation = Quaternion.identity;

                    InventoryItem invItem = newItem.GetComponent<InventoryItem>();
                    if (invItem != null)
                    {
                        invItem.itemScriptableObject = itemScriptable;
                    }

                    Canvas.ForceUpdateCanvases();

                    InventorySlots slot = slots[itemData.slotIndex].GetComponent<InventorySlots>();
                    if (slot != null)
                    {
                        slot.SetHeldItem(newItem);
                    }
                }
            }
        }

        if (equipmentManager != null && saveData.equipment != null)
        {
            LoadEquipmentItem(saveData.equipment.weaponName, EquipmentSlot.SlotType.Weapon);
            LoadEquipmentItem(saveData.equipment.armorName, EquipmentSlot.SlotType.Armor);
            LoadEquipmentItem(saveData.equipment.helmetName, EquipmentSlot.SlotType.Helmet);
            LoadEquipmentItem(saveData.equipment.bootsName, EquipmentSlot.SlotType.Boots);
        }

        Debug.Log($"<color=green>✓ Inventory Loaded! ({saveData.items.Count} items restored)</color>");
    }

    private void LoadEquipmentItem(string itemName, EquipmentSlot.SlotType slotType)
    {
        if (string.IsNullOrEmpty(itemName)) return;

        Item itemScriptable = FindItemByName(itemName);
        if (itemScriptable == null) return;

        EquipmentSlot slot = equipmentManager.GetSlotByType(slotType);
        if (slot == null) return;

        Transform itemsContainer = slot.transform.parent.parent.Find("Items");
        if (itemsContainer != null)
        {
            GameObject newItem = Instantiate(itemPrefab, itemsContainer);

            RectTransform newItemRect = newItem.GetComponent<RectTransform>();
            newItemRect.localScale = Vector3.one;
            newItemRect.localRotation = Quaternion.identity;

            InventoryItem invItem = newItem.GetComponent<InventoryItem>();
            if (invItem != null)
            {
                invItem.itemScriptableObject = itemScriptable;
            }

            Canvas.ForceUpdateCanvases();
            slot.SetEquippedItem(newItem);
        }
    }

    private void ClearCurrentInventory()
    {
        GameObject[] slots = GetSlotsFromInventoryManager();

        foreach (GameObject slotObj in slots)
        {
            if (slotObj == null) continue;

            InventorySlots slot = slotObj.GetComponent<InventorySlots>();
            if (slot != null && slot.heldItem != null)
            {
                Destroy(slot.heldItem);
                slot.heldItem = null;
            }
        }

        if (equipmentManager != null)
        {
            ClearEquipmentSlot(EquipmentSlot.SlotType.Weapon);
            ClearEquipmentSlot(EquipmentSlot.SlotType.Armor);
            ClearEquipmentSlot(EquipmentSlot.SlotType.Helmet);
            ClearEquipmentSlot(EquipmentSlot.SlotType.Boots);
        }
    }

    private void ClearEquipmentSlot(EquipmentSlot.SlotType slotType)
    {
        EquipmentSlot slot = equipmentManager.GetSlotByType(slotType);
        if (slot != null && slot.equippedItem != null)
        {
            Destroy(slot.equippedItem);
            slot.ClearSlot();
            equipmentManager.UnequipItem(slotType);
        }
    }

    private Item FindItemByName(string itemName)
    {
        if (allItems == null || allItems.Length == 0)
        {
            LoadAllItems();
        }

        foreach (Item item in allItems)
        {
            if (item != null && item.Name == itemName)
            {
                return item;
            }
        }

        Debug.LogWarning($"Item not found: '{itemName}'. Available items:");
        foreach (Item item in allItems)
        {
            Debug.LogWarning($"  - {item.Name}");
        }
        return null;
    }

    private GameObject[] GetSlotsFromInventoryManager()
    {
        System.Reflection.FieldInfo fieldInfo = typeof(InventoryManager).GetField("slots",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public);

        if (fieldInfo != null)
        {
            return (GameObject[])fieldInfo.GetValue(inventoryManager);
        }

        Debug.LogError("Could not access slots from InventoryManager!");
        return new GameObject[0];
    }

    public void DeleteSaveData()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.Save();
            Debug.Log("<color=yellow>Save data deleted!</color>");
        }
        else
        {
            Debug.Log("No save data to delete.");
        }
    }
}
