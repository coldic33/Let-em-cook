using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string itemName;
    public Sprite itemIcon;
    
    public void Interact()
    {
        bool added = InventorySlot.Instance.AddItem(itemName, itemIcon);
        
        if (added)
        {
            Debug.Log("Got an item!");
        }
        else
        {
            Debug.Log("Inventory full!");
        }
    }
}