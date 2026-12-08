
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public GameObject InventoryPanel;
    public Transform[] slots; //the 4 slots of the inventory
    public GameObject[] itemIcons; //the icons of the items, hidden until the player collects them

    //items Alex keeps for level 5
    public GameObject triangleIcon;
    public GameObject moonIcon;
    public GameObject sunIcon; // Sun Symbol from level 4

    private int itemCount = 0;
    private List<GameObject> items = new List<GameObject>();
    private bool inventoryOpen = false;

    void Start()
    {
          InventoryPanel.SetActive(false);

        for (int i = 0; i < itemIcons.Length; i++)
        {
            if (itemIcons[i] != null)
            itemIcons[i].SetActive(false);
        }

        if (PlayerStats.hasTriangle && triangleIcon != null)
            AddItem(triangleIcon);

        if (PlayerStats.hasMoon && moonIcon != null)
            AddItem(moonIcon);

        if (PlayerStats.hasSun && sunIcon != null)
            AddItem(sunIcon);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            inventoryOpen = !inventoryOpen; //if true turn to false, if false turn to true 
            InventoryPanel.SetActive(inventoryOpen);
        }
    }

    public void CloseInventory()
    {
        inventoryOpen = false;
        InventoryPanel.SetActive(false);
    }

    //add collected item to next empty slot
    public void AddItem(GameObject icon)
    {
        if (icon == null) return;
        if (items.Contains(icon)) return;

        if (itemCount < slots.Length)
        {
            icon.transform.SetParent(slots[itemCount], false);
            icon.SetActive(true);
            items.Add(icon);
            itemCount++;
        }
    }

    //add Sun Symbol
    public void AddSunSymbol()
    {
        AddItem(sunIcon);
    }

    //remove item and fill the empty slot
    public void RemoveItem(GameObject icon)
    {
        if (items.Contains(icon) == false) return;

        items.Remove(icon);
        icon.SetActive(false);
        itemCount = items.Count;

        for (int i = 0; i < items.Count; i++)
        {
            items[i].transform.SetParent(slots[i], false);
        }
    }
}
