using UnityEngine;
using System.Collections;

public class Cooker : MonoBehaviour
{
    [SerializeField] private string requiredItem = "Rawbeef";
    [SerializeField] private string outputItem = "Cookedbeef";
    [SerializeField] private Sprite outputIcon;
    [SerializeField] private float cookTime = 5f;
    
    [Header("Sprites")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite cookingSprite;
    [SerializeField] private Sprite cookedSprite;
    
    private SpriteRenderer spriteRenderer;
    private bool isCooking = false;
    private bool isCooked = false;
    private Coroutine cookingCoroutine;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && idleSprite != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }
    
    public void Interact()
    {
        // If already cooking
        if (isCooking)
        {
            Debug.Log("Beef is already cooking! Wait...");
            return;
        }
        
        // If already cooked
        if (isCooked)
        {
            GiveCookedBeef();
            return;
        }
        
        // Check if player has raw beef (case-insensitive)
        if (InventorySlot.Instance.HasItem() && 
            InventorySlot.Instance.GetCurrentItem().ToLower() == requiredItem.ToLower())
        {
            InventorySlot.Instance.RemoveItem();
            StartCooking();
        }
        else
        {
            Debug.Log($"Need {requiredItem} to cook!");
        }
    }
    
    void StartCooking()
    {
        isCooking = true;
        isCooked = false;
        
        // Change to cooking sprite
        if (spriteRenderer != null && cookingSprite != null)
        {
            spriteRenderer.sprite = cookingSprite;
        }
        
        cookingCoroutine = StartCoroutine(CookingProcess());
        Debug.Log("Started cooking beef!");
    }
    
    IEnumerator CookingProcess()
    {
        // Cook for specified time
        yield return new WaitForSeconds(cookTime);
        
        // Cooking finished
        isCooking = false;
        isCooked = true;
        
        // Change to cooked sprite
        if (spriteRenderer != null && cookedSprite != null)
        {
            spriteRenderer.sprite = cookedSprite;
        }
        
        Debug.Log("Beef is cooked and ready!");
    }
    
    void GiveCookedBeef()
    {
        bool added = InventorySlot.Instance.AddItem(outputItem, outputIcon);
        
        if (added)
        {
            Debug.Log("Got Cooked Beef!");
            
            // Reset cooker
            isCooked = false;
            isCooking = false;
            
            // Stop cooking coroutine if still running
            if (cookingCoroutine != null)
            {
                StopCoroutine(cookingCoroutine);
                cookingCoroutine = null;
            }
            
            // Change back to idle sprite
            if (spriteRenderer != null && idleSprite != null)
            {
                spriteRenderer.sprite = idleSprite;
            }
        }
        else
        {
            Debug.Log("Inventory full! Can't take cooked beef.");
        }
    }
    
    public string GetItemName() => "Cooker";
}