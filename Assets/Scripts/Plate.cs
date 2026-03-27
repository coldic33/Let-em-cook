using UnityEngine;

public class Plate : MonoBehaviour
{
    [Header("Plate Settings")]
    [SerializeField] private bool allowInteraction = true;
    
    [Header("Item Slots")]
    [SerializeField] private SpriteRenderer slot1; // Left food slot
    [SerializeField] private SpriteRenderer slot2; // Center food slot
    [SerializeField] private SpriteRenderer slot3; // Right food slot
    [SerializeField] private SpriteRenderer sauceSlot; // Sauce slot (4th slot)
    
    [Header("Sauce Visuals")]
    [SerializeField] private Sprite sauce1Sprite; // Sprite for 1 sauce
    [SerializeField] private Sprite sauce2Sprite; // Sprite for 2 sauces
    [SerializeField] private Sprite sauce3Sprite; // Sprite for 3 sauces
    
    [Header("Allowed Items")]
    [SerializeField] private string[] allowedFoodItems = { "Fries", "Coke", "Orange", "Burger" };
    [SerializeField] private string sauceItem = "Sauce";
    
    private string[] placedFoodItems = new string[3];
    private Sprite[] placedFoodIcons = new Sprite[3];
    private bool[] hasFoodItem = new bool[3];
    
    private int sauceCount = 0;
    
    void Start()
    {
        ClearPlate();
    }
    
    public void Interact()
    {
        if (!allowInteraction)
        {
            Debug.Log("This plate cannot be used!");
            return;
        }
        
        if (!InventorySlot.Instance.HasItem())
        {
            Debug.Log("Nothing to place on plate!");
            return;
        }
        
        string playerItem = InventorySlot.Instance.GetCurrentItem();
        Sprite playerIcon = InventorySlot.Instance.GetCurrentIcon();
        
        // Check if it's sauce
        if (string.Equals(playerItem, sauceItem, System.StringComparison.OrdinalIgnoreCase))
        {
            AddSauce();
        }
        else
        {
            // Check if it's a food item
            bool isFoodAllowed = false;
            foreach (string allowed in allowedFoodItems)
            {
                if (string.Equals(playerItem, allowed, System.StringComparison.OrdinalIgnoreCase))
                {
                    isFoodAllowed = true;
                    break;
                }
            }
            
            if (isFoodAllowed)
            {
                AddFoodItem(playerItem, playerIcon);
            }
            else
            {
                Debug.Log($"Cannot place {playerItem} on plate!");
            }
        }
    }
    
    void AddSauce()
    {
        if (sauceCount >= 3)
        {
            Debug.Log("Maximum sauce already on plate!");
            return;
        }
        
        // Remove sauce from inventory
        InventorySlot.Instance.RemoveItem();
        sauceCount++;
        
        // Update sauce visual
        UpdateSauceVisual();
        
        Debug.Log($"Added sauce to plate! Total sauces: {sauceCount}");
    }
    
    void UpdateSauceVisual()
    {
        if (sauceSlot == null) return;
        
        sauceSlot.enabled = true;
        
        switch (sauceCount)
        {
            case 1:
                if (sauce1Sprite != null)
                    sauceSlot.sprite = sauce1Sprite;
                break;
            case 2:
                if (sauce2Sprite != null)
                    sauceSlot.sprite = sauce2Sprite;
                break;
            case 3:
                if (sauce3Sprite != null)
                    sauceSlot.sprite = sauce3Sprite;
                break;
        }
        
        Debug.Log($"Sauce visual updated: {sauceCount} sauce(s)");
    }
    
    void AddFoodItem(string itemName, Sprite itemIcon)
    {
        // Find first empty food slot
        int emptySlot = -1;
        for (int i = 0; i < hasFoodItem.Length; i++)
        {
            if (!hasFoodItem[i])
            {
                emptySlot = i;
                break;
            }
        }
        
        if (emptySlot == -1)
        {
            Debug.Log("Plate is full! Can't place more food items.");
            return;
        }
        
        // Remove from inventory
        InventorySlot.Instance.RemoveItem();
        
        // Place on plate
        placedFoodItems[emptySlot] = itemName;
        placedFoodIcons[emptySlot] = itemIcon;
        hasFoodItem[emptySlot] = true;
        
        // Show sprite in the corresponding slot
        SpriteRenderer targetSlot = GetFoodSlotRenderer(emptySlot);
        if (targetSlot != null && itemIcon != null)
        {
            targetSlot.sprite = itemIcon;
            targetSlot.enabled = true;
        }
        
        Debug.Log($"Placed {itemName} on plate slot {emptySlot + 1}");
    }
    
    SpriteRenderer GetFoodSlotRenderer(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0: return slot1;
            case 1: return slot2;
            case 2: return slot3;
            default: return null;
        }
    }
    
    public void ClearPlate()
    {
        // Clear food slots
        for (int i = 0; i < 3; i++)
        {
            placedFoodItems[i] = null;
            placedFoodIcons[i] = null;
            hasFoodItem[i] = false;
            
            SpriteRenderer slot = GetFoodSlotRenderer(i);
            if (slot != null)
            {
                slot.sprite = null;
                slot.enabled = false;
            }
        }
        
        // Clear sauce slot
        sauceCount = 0;
        if (sauceSlot != null)
        {
            sauceSlot.sprite = null;
            sauceSlot.enabled = false;
        }
    }
    
    public bool HasAnyItems()
    {
        // Check if any food items exist
        for (int i = 0; i < hasFoodItem.Length; i++)
        {
            if (hasFoodItem[i]) return true;
        }
        // Check if sauce exists
        return sauceCount > 0;
    }
    
    public int GetSauceCount() => sauceCount;
    public string[] GetPlacedFoodItems() => placedFoodItems;
}