using UnityEngine;
using System.Collections.Generic;

public class Table : MonoBehaviour
{
    [Header("Table Settings")]
    [SerializeField] private SpriteRenderer itemDisplay;
    
    [Header("Recipes")]
    [SerializeField] private List<Recipe> recipes = new List<Recipe>();
    
    private string placedItem = null;
    private Sprite placedIcon = null;
    private bool hasItem = false;
    
    [System.Serializable]
    public class Recipe
    {
        public string item1;
        public string item2;
        public string resultItem;
        public Sprite resultIcon;
    }
    
    void Start()
    {
        if (itemDisplay == null)
        {
            itemDisplay = GetComponentInChildren<SpriteRenderer>();
        }
        
        // Add default recipes if needed
        if (recipes.Count == 0)
        {
            recipes.Add(new Recipe 
            { 
                item1 = "Cooked beef", 
                item2 = "Bread", 
                resultItem = "Burger",
                resultIcon = null
            });
        }
        
        ClearTable();
    }
    
    public void Interact()
    {
        // If table has an item
        if (hasItem)
        {
            // Check if player has an item to combine
            if (InventorySlot.Instance.HasItem())
            {
                TryCombine();
            }
            else
            {
                PickUpItem();
            }
        }
        else
        {
            // Table is empty, place item if player has one
            if (InventorySlot.Instance.HasItem())
            {
                PlaceItem();
            }
            else
            {
                Debug.Log("Nothing to place on table!");
            }
        }
    }
    
    void PlaceItem()
    {
        string playerItem = InventorySlot.Instance.GetCurrentItem();
        Sprite playerIcon = InventorySlot.Instance.GetCurrentIcon();
        
        // Remove from inventory and place on table
        InventorySlot.Instance.RemoveItem();
        SetTableItem(playerItem, playerIcon);
        
        Debug.Log($"Placed {playerItem} on table");
    }
    
    void PickUpItem()
    {
        bool added = InventorySlot.Instance.AddItem(placedItem, placedIcon);
        if (added)
        {
            ClearTable();
            Debug.Log($"Picked up {placedItem} from table");
        }
        else
        {
            Debug.Log("Inventory full!");
        }
    }
    
    void TryCombine()
    {
        string playerItem = InventorySlot.Instance.GetCurrentItem();
        string tableItem = placedItem;
        
        Debug.Log($"Trying to combine: player has '{playerItem}', table has '{tableItem}'");
        
        foreach (Recipe recipe in recipes)
        {
            if ((string.Equals(playerItem, recipe.item1, System.StringComparison.OrdinalIgnoreCase) && 
                 string.Equals(tableItem, recipe.item2, System.StringComparison.OrdinalIgnoreCase)) ||
                (string.Equals(playerItem, recipe.item2, System.StringComparison.OrdinalIgnoreCase) && 
                 string.Equals(tableItem, recipe.item1, System.StringComparison.OrdinalIgnoreCase)))
            {
                // Remove both items
                InventorySlot.Instance.RemoveItem();
                ClearTable();
                
                // Add result item
                bool added = InventorySlot.Instance.AddItem(recipe.resultItem, recipe.resultIcon);
                
                if (added)
                {
                    Debug.Log($"Combined {recipe.item1} and {recipe.item2} to make {recipe.resultItem}!");
                }
                else
                {
                    Debug.Log("Inventory full! Cannot combine.");
                }
                return;
            }
        }
        
        // No valid combination found, just pick up table item
        Debug.Log($"Cannot combine {playerItem} and {tableItem}");
        PickUpItem();
    }
    
    void ClearTable()
    {
        placedItem = null;
        placedIcon = null;
        hasItem = false;
        
        if (itemDisplay != null)
        {
            itemDisplay.sprite = null;
            itemDisplay.enabled = false;
        }
    }
    
    public void SetTableItem(string itemName, Sprite itemIcon)
    {
        placedItem = itemName;
        placedIcon = itemIcon;
        hasItem = true;
        
        if (itemDisplay != null && itemIcon != null)
        {
            itemDisplay.sprite = itemIcon;
            itemDisplay.enabled = true;
        }
    }
    
    public bool HasItem() => hasItem;
    public string GetPlacedItem() => placedItem;
}