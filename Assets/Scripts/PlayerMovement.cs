using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    
    [Header("Sprites")]
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite downSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;
    [SerializeField] private Sprite idleSprite;
    
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;
    private Vector2 lastDirection = Vector2.down;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer == null)
        {
            Debug.LogError("No SpriteRenderer found on player!");
        }
        
        if (idleSprite != null)
            spriteRenderer.sprite = idleSprite;
    }
    
    void Update()
    {
        // Check if game is active
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive())
        {
            movement = Vector2.zero;
            return;
        }
        
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        
        UpdateSprite();
    }
    
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
    
    void UpdateSprite()
    {
        if (spriteRenderer == null) return;
        
        if (movement.x > 0.1f)
        {
            if (rightSprite != null)
                spriteRenderer.sprite = rightSprite;
            lastDirection = Vector2.right;
        }
        else if (movement.x < -0.1f)
        {
            if (leftSprite != null)
                spriteRenderer.sprite = leftSprite;
            lastDirection = Vector2.left;
        }
        else if (movement.y > 0.1f)
        {
            if (upSprite != null)
                spriteRenderer.sprite = upSprite;
            lastDirection = Vector2.up;
        }
        else if (movement.y < -0.1f)
        {
            if (downSprite != null)
                spriteRenderer.sprite = downSprite;
            lastDirection = Vector2.down;
        }
        else
        {
            if (idleSprite != null)
            {
                spriteRenderer.sprite = idleSprite;
            }
            else
            {
                if (lastDirection == Vector2.right && rightSprite != null)
                    spriteRenderer.sprite = rightSprite;
                else if (lastDirection == Vector2.left && leftSprite != null)
                    spriteRenderer.sprite = leftSprite;
                else if (lastDirection == Vector2.up && upSprite != null)
                    spriteRenderer.sprite = upSprite;
                else if (lastDirection == Vector2.down && downSprite != null)
                    spriteRenderer.sprite = downSprite;
            }
        }
    }
}