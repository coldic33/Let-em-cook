using UnityEngine;
using System.Collections;

public class FriesFryer : MonoBehaviour
{
    [SerializeField] private string requiredItem = "Salt";
    [SerializeField] private string outputItem = "Fries";
    [SerializeField] private Sprite outputIcon;
    [SerializeField] private float cookTime = 5f;
    
    [Header("Colors")]
    [SerializeField] private Color offColor = new Color(209f/255f, 209f/255f, 209f/255f);
    [SerializeField] private Color cookingColor = Color.white;
    
    private SpriteRenderer spriteRenderer;
    private bool isCooking = false;
    private bool isCooked = false;
    private Coroutine cookingCoroutine;
    private Coroutine blinkCoroutine;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = offColor;
        }
    }
    
    public void Interact()
    {
        // If already cooked, give fries
        if (isCooked)
        {
            GiveFries();
            return;
        }
        
        // If cooking, don't allow interaction
        if (isCooking)
        {
            Debug.Log("Fries are cooking! Wait a moment...");
            return;
        }
        
        // Check if player has salt
        if (InventorySlot.Instance.HasItem() && InventorySlot.Instance.GetCurrentItem() == requiredItem)
        {
            // Remove salt and start cooking
            InventorySlot.Instance.RemoveItem();
            StartCooking();
        }
        else
        {
            Debug.Log($"Need {requiredItem} to cook fries!");
        }
    }
    
    void StartCooking()
    {
        isCooking = true;
        isCooked = false;
        cookingCoroutine = StartCoroutine(CookingProcess());
        Debug.Log("Started cooking fries!");
    }
    
    IEnumerator CookingProcess()
    {
        // Start cooking color
        if (spriteRenderer != null)
        {
            spriteRenderer.color = cookingColor;
        }
        
        // Cook for specified time
        yield return new WaitForSeconds(cookTime);
        
        // Cooking finished
        isCooking = false;
        isCooked = true;
        
        // Start blinking effect
        blinkCoroutine = StartCoroutine(BlinkEffect());
        
        Debug.Log("Fries are ready!");
    }
    
    IEnumerator BlinkEffect()
    {
        float blinkInterval = 0.5f;
        
        while (isCooked)
        {
            // Interchange between white and grey
            if (spriteRenderer != null)
            {
                if (spriteRenderer.color == cookingColor)
                {
                    spriteRenderer.color = offColor;
                }
                else
                {
                    spriteRenderer.color = cookingColor;
                }
            }
            
            yield return new WaitForSeconds(blinkInterval);
        }
    }
    
    void GiveFries()
    {
        bool added = InventorySlot.Instance.AddItem(outputItem, outputIcon);
        
        if (added)
        {
            Debug.Log("Got Fries!");
            
            // Reset fryer
            isCooked = false;
            isCooking = false;
            
            // Stop blink coroutine
            if (blinkCoroutine != null)
            {
                StopCoroutine(blinkCoroutine);
                blinkCoroutine = null;
            }
            
            // Stop cooking coroutine if still running
            if (cookingCoroutine != null)
            {
                StopCoroutine(cookingCoroutine);
                cookingCoroutine = null;
            }
            
            // Reset color to off
            if (spriteRenderer != null)
            {
                spriteRenderer.color = offColor;
            }
        }
        else
        {
            Debug.Log("Inventory full! Can't take fries.");
        }
    }
    
    public string GetItemName() => "Fryer";
}