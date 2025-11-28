using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public string Name;
    public Sprite icon;
    public GameObject prefab;
    public int stackMax;

    [TextArea(3, 5)]
    public string description;
    public int damage;
    public int weight;
    public string rarity;

}
