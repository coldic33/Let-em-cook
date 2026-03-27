using UnityEngine;

public class RubbishBin : MonoBehaviour
{
    [SerializeField] private string binName = "Rubbish Bin";
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite highlightedSprite;
    
    private SpriteRenderer spriteRenderer;
    private bool isHighlighted = false;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (normalSprite == null && spriteRenderer != null)
        {
            normalSprite = spriteRenderer.sprite;
        }
    }
    
    public void Interact()
    {
        if (!GameManager.Instance.IsGameActive()) return;
        
        if (InventorySlot.Instance.HasItem())
        {
            string removedItem = InventorySlot.Instance.GetCurrentItem();
            InventorySlot.Instance.RemoveItem();
            
            // Deduct points for throwing away items
            GameManager.Instance.OnItemThrown();
            
            Debug.Log($"Threw away {removedItem}! -5 points");
        }
        else
        {
            Debug.Log("Nothing to throw away!");
        }
    }
    
    public string GetBinName() => binName;
    
    public void OnHandEnter()
    {
        if (!isHighlighted && highlightedSprite != null)
        {
            spriteRenderer.sprite = highlightedSprite;
            isHighlighted = true;
        }
    }
    
    public void OnHandExit()
    {
        if (isHighlighted)
        {
            spriteRenderer.sprite = normalSprite;
            isHighlighted = false;
        }
    }
}