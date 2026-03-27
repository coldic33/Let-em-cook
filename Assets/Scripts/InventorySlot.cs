using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    public static InventorySlot Instance { get; private set; }
    
    [SerializeField] private SpriteRenderer itemSprite;
    [SerializeField] private SpriteRenderer outlineSprite;
    
    private string currentItem = null;
    private Sprite currentIcon = null;
    
    void Awake()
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
    
    void Start()
    {
        ClearSlot();
    }
    
    public bool AddItem(string itemName, Sprite itemIcon)
    {
        if (!string.IsNullOrEmpty(currentItem))
            return false;
        
        currentItem = itemName;
        currentIcon = itemIcon;
        
        if (itemSprite != null && itemIcon != null)
        {
            itemSprite.sprite = itemIcon;
            itemSprite.enabled = true;
        }
        
        return true;
    }
    
    public void RemoveItem()
    {
        ClearSlot();
    }
    
    private void ClearSlot()
    {
        currentItem = null;
        currentIcon = null;
        
        if (itemSprite != null)
        {
            itemSprite.sprite = null;
            itemSprite.enabled = false;
        }
        
        if (outlineSprite != null)
        {
            outlineSprite.enabled = true;
        }
    }
    
    public bool HasItem() => !string.IsNullOrEmpty(currentItem);
    public string GetCurrentItem() => currentItem;
    public Sprite GetCurrentIcon() => currentIcon; 
}