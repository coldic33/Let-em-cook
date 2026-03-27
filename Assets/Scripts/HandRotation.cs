using UnityEngine;

public class HandRotation : MonoBehaviour
{
    private float offsetAngle = 0f;
    
    private Transform playerTransform;
    private Vector2 lastMoveDirection;
    
    void Start()
    {
        playerTransform = transform.parent;
        lastMoveDirection = Vector2.down;
    }
    
    void Update()
    {
        if (playerTransform != null)
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            
            Vector2 moveDirection = new Vector2(horizontal, vertical).normalized;
            
            if (moveDirection != Vector2.zero)
            {
                lastMoveDirection = moveDirection;
                
                float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
                angle += offsetAngle;
                transform.rotation = Quaternion.Euler(0, 0, angle);
            }
        }
    }
}