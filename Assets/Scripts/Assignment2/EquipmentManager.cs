using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance;

    [Header("Equipment Slots")]
    [SerializeField] private EquipmentSlot weaponSlot;
    [SerializeField] private EquipmentSlot armorSlot;
    [SerializeField] private EquipmentSlot helmetSlot;
    [SerializeField] private EquipmentSlot bootsSlot;

    [Header("Player Data")]
    [SerializeField] private PlayerData playerData;

    [Header("Player Visual")]
    [SerializeField] private Transform playerHandTransform;
    [SerializeField] private GameObject equippedWeaponModel;

    [Header("Stats Display")]
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI manaText;
    [SerializeField] private TextMeshProUGUI armorText;
    [SerializeField] private TextMeshProUGUI physicalDmgText;
    [SerializeField] private TextMeshProUGUI magicDmgText;

    private Item currentWeapon;
    private Item currentArmor;
    private Item currentHelmet;
    private Item currentBoots;

    private int baseHealth;
    private int baseMana;
    private int baseArmor;
    private int basePhysicalDmg;
    private int baseMagicDmg;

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
        if (playerData != null)
        {
            baseHealth = playerData.health;
            baseMana = playerData.mana;
            baseArmor = playerData.armor;
            basePhysicalDmg = playerData.physicaldmg;
            baseMagicDmg = playerData.magicdmg;
        }

        UpdateStatsDisplay();
    }

    public void EquipItem(Item item, EquipmentSlot.SlotType slotType)
    {
        if (item == null || playerData == null) return;

        switch (slotType)
        {
            case EquipmentSlot.SlotType.Weapon:
                currentWeapon = item;
                playerData.physicaldmg = basePhysicalDmg + item.damage;
                UpdateWeaponVisual(item);
                Debug.Log($"Equipped Weapon: {item.Name} (+{item.damage} damage)");
                break;

            case EquipmentSlot.SlotType.Armor:
                currentArmor = item;
                playerData.armor = baseArmor + item.weight;
                Debug.Log($"Equipped Armor: {item.Name} (+{item.weight} armor)");
                break;

            case EquipmentSlot.SlotType.Helmet:
                currentHelmet = item;
                playerData.armor = baseArmor + item.weight;
                Debug.Log($"Equipped Helmet: {item.Name} (+{item.weight} armor)");
                break;

            case EquipmentSlot.SlotType.Boots:
                currentBoots = item;
                Debug.Log($"Equipped Boots: {item.Name}");
                break;
        }

        UpdateStatsDisplay();
    }

    public void UnequipItem(EquipmentSlot.SlotType slotType)
    {
        if (playerData == null) return;

        switch (slotType)
        {
            case EquipmentSlot.SlotType.Weapon:
                if (currentWeapon != null)
                {
                    playerData.physicaldmg = basePhysicalDmg;
                    RemoveWeaponVisual();
                    Debug.Log($"Unequipped Weapon: {currentWeapon.Name}");
                    currentWeapon = null;
                }
                break;

            case EquipmentSlot.SlotType.Armor:
                if (currentArmor != null)
                {
                    playerData.armor = baseArmor;
                    Debug.Log($"Unequipped Armor: {currentArmor.Name}");
                    currentArmor = null;
                }
                break;

            case EquipmentSlot.SlotType.Helmet:
                if (currentHelmet != null)
                {
                    playerData.armor = baseArmor;
                    Debug.Log($"Unequipped Helmet: {currentHelmet.Name}");
                    currentHelmet = null;
                }
                break;

            case EquipmentSlot.SlotType.Boots:
                if (currentBoots != null)
                {
                    Debug.Log($"Unequipped Boots: {currentBoots.Name}");
                    currentBoots = null;
                }
                break;
        }

        UpdateStatsDisplay();
    }

    private void UpdateWeaponVisual(Item weapon)
    {
        RemoveWeaponVisual();

        if (playerHandTransform != null && weapon.prefab != null)
        {
            equippedWeaponModel = Instantiate(weapon.prefab, playerHandTransform);
            equippedWeaponModel.transform.localPosition = Vector3.zero;
            equippedWeaponModel.transform.localRotation = Quaternion.identity;
            equippedWeaponModel.transform.localScale = Vector3.one * 0.5f;

            Rigidbody rb = equippedWeaponModel.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Destroy(rb);
            }

            Collider col = equippedWeaponModel.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            Weapon weaponScript = equippedWeaponModel.GetComponent<Weapon>();
            if (weaponScript != null)
            {
                Destroy(weaponScript);
            }

            Canvas canvas = equippedWeaponModel.GetComponentInChildren<Canvas>();
            if (canvas != null)
            {
                Destroy(canvas.gameObject);
            }
        }
    }

    private void RemoveWeaponVisual()
    {
        if (equippedWeaponModel != null)
        {
            Destroy(equippedWeaponModel);
            equippedWeaponModel = null;
        }
    }

    private void UpdateStatsDisplay()
    {
        if (playerData == null) return;

        if (healthText != null)
        {
            healthText.text = $"Health: {playerData.health}";
        }

        if (manaText != null)
        {
            manaText.text = $"Mana: {playerData.mana}";
        }

        if (armorText != null)
        {
            armorText.text = $"Armor: {playerData.armor}";
        }

        if (physicalDmgText != null)
        {
            physicalDmgText.text = $"Physical Dmg: {playerData.physicaldmg}";
        }

        if (magicDmgText != null)
        {
            magicDmgText.text = $"Magic Dmg: {playerData.magicdmg}";
        }
    }

    public EquipmentSlot GetSlotByType(EquipmentSlot.SlotType type)
    {
        switch (type)
        {
            case EquipmentSlot.SlotType.Weapon:
                return weaponSlot;
            case EquipmentSlot.SlotType.Armor:
                return armorSlot;
            case EquipmentSlot.SlotType.Helmet:
                return helmetSlot;
            case EquipmentSlot.SlotType.Boots:
                return bootsSlot;
            default:
                return null;
        }
    }

    public Item GetEquippedWeapon()
    {
        return currentWeapon;
    }

    public Item GetEquippedArmor()
    {
        return currentArmor;
    }

    public Item GetEquippedHelmet()
    {
        return currentHelmet;
    }

    public Item GetEquippedBoots()
    {
        return currentBoots;
    }
}
