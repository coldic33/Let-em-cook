using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Customer : MonoBehaviour
{
    [Header("Order Settings")]
    [SerializeField] private int minItems = 1;
    [SerializeField] private int maxItems = 3;
    
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float respawnDelay = 3f;
    
    [Header("Sprites")]
    [SerializeField] private List<Sprite> customerSprites = new List<Sprite>();
    
    [Header("Order Display")]
    [SerializeField] private SpriteRenderer orderSlot1;
    [SerializeField] private SpriteRenderer orderSlot2;
    [SerializeField] private SpriteRenderer orderSlot3;
    
    [Header("Item Sprites")]
    [SerializeField] private Sprite burgerSprite;
    [SerializeField] private Sprite cokeSprite;
    [SerializeField] private Sprite orangeSprite;
    [SerializeField] private Sprite friesSprite;
    
    private SpriteRenderer spriteRenderer;
    private List<OrderItem> currentOrder = new List<OrderItem>();
    private bool isServed = false;
    private bool isWalking = false;
    private bool isExiting = false;
    private bool isRespawning = false;
    private bool hasGeneratedOrder = false;
    private Vector2 targetPosition;
    private int customerId;
    private Vector2 entryPoint;
    private Vector2 orderPoint;
    private Vector2 exitPoint;
    private Plate assignedPlate;
    private ServingCounter assignedCounter;
    
    [System.Serializable]
    public class OrderItem
    {
        public string itemName;
        public Sprite itemSprite;
        public int sauceCount;
    }
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Start()
    {
        // Start the customer cycle
        StartCoroutine(CustomerCycle());
    }
    
    IEnumerator CustomerCycle()
    {
        while (true)
        {
            // Wait for respawn delay
            if (isRespawning)
            {
                yield return new WaitForSeconds(respawnDelay);
                isRespawning = false;
            }
            
            // Change sprite to a random one
            ChangeRandomSprite();
            
            // Start walking in
            transform.position = entryPoint;
            isWalking = true;
            isExiting = false;
            isServed = false;
            hasGeneratedOrder = false;
            targetPosition = orderPoint;
            spriteRenderer.enabled = true;
            Debug.Log($"Customer {customerId} walking in from {entryPoint} to {orderPoint}");
            
            // Wait until customer reaches order point
            yield return new WaitUntil(() => !isWalking);
            
            Debug.Log($"Customer {customerId} reached order point at {orderPoint}");
            
            // Generate new order
            GenerateNewOrder();
            hasGeneratedOrder = true;
            
            // Wait until customer is served
            yield return new WaitUntil(() => isServed);
            
            // Start walking out
            isWalking = true;
            isExiting = true;
            targetPosition = exitPoint;
            Debug.Log($"Customer {customerId} walking out to {exitPoint}");
            
            // Wait until customer exits
            yield return new WaitUntil(() => isWalking == false);
            
            // Mark for respawn
            isRespawning = true;
            
            // Clear order display
            ClearOrderSlots();
            
            // Hide customer while respawning
            spriteRenderer.enabled = false;
        }
    }
    
    void ChangeRandomSprite()
    {
        if (customerSprites.Count > 0)
        {
            int randomIndex = Random.Range(0, customerSprites.Count);
            spriteRenderer.sprite = customerSprites[randomIndex];
            Debug.Log($"Customer {customerId} changed to sprite {randomIndex}");
        }
    }
    
    public void Initialize(Vector2 entry, Vector2 order, Vector2 exit, int id, ServingCounter counter)
    {
        entryPoint = entry;
        orderPoint = order;
        exitPoint = exit;
        customerId = id;
        assignedCounter = counter;
        
        Debug.Log($"Customer {customerId} initialized with entry:{entry}, order:{order}, exit:{exit}");
    }
    
    public void SetAssignedPlate(Plate plate)
    {
        assignedPlate = plate;
    }
    
    void Update()
    {
        if (isWalking)
        {
            MoveToTarget();
        }
    }
    
    void MoveToTarget()
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, walkSpeed * Time.deltaTime);
        
        if (Vector2.Distance(transform.position, targetPosition) < 0.05f)
        {
            isWalking = false;
            Debug.Log($"Customer {customerId} reached {targetPosition}");
        }
    }
    
    public void GenerateNewOrder()
    {
        currentOrder.Clear();
        
        int itemCount = Random.Range(minItems, maxItems + 1);
        string[] availableItems = { "Burger", "Coke", "Orange", "Fries" };
        Sprite[] availableSprites = { burgerSprite, cokeSprite, orangeSprite, friesSprite };
        
        Debug.Log($"Customer {customerId} generating order with {itemCount} items");
        
        for (int i = 0; i < itemCount; i++)
        {
            int randomIndex = Random.Range(0, availableItems.Length);
            string itemName = availableItems[randomIndex];
            Sprite itemSprite = availableSprites[randomIndex];
            
            int sauceNeeded = 0;
            if (itemName == "Fries")
            {
                int friesCount = 1;
                foreach (var existingItem in currentOrder)
                {
                    if (existingItem.itemName == "Fries")
                    {
                        friesCount++;
                    }
                }
                sauceNeeded = friesCount;
            }
            
            currentOrder.Add(new OrderItem
            {
                itemName = itemName,
                itemSprite = itemSprite,
                sauceCount = sauceNeeded
            });
        }
        
        UpdateSauceCounts();
        DisplayOrder();
        
        string logMessage = $"Customer {customerId} ORDER: ";
        foreach (var item in currentOrder)
        {
            logMessage += item.itemName;
            if (item.sauceCount > 0)
            {
                logMessage += $" (x{item.sauceCount} sauce)";
            }
            logMessage += ", ";
        }
        Debug.Log(logMessage);
    }
    
    void UpdateSauceCounts()
    {
        int totalFries = 0;
        foreach (var item in currentOrder)
        {
            if (item.itemName == "Fries")
            {
                totalFries++;
            }
        }
        
        foreach (var item in currentOrder)
        {
            if (item.itemName == "Fries")
            {
                item.sauceCount = totalFries;
            }
        }
    }
    
    void DisplayOrder()
    {
        ClearOrderSlots();
        
        Debug.Log($"Customer {customerId} displaying {currentOrder.Count} items");
        
        for (int i = 0; i < currentOrder.Count && i < 3; i++)
        {
            SpriteRenderer targetSlot = GetOrderSlot(i);
            if (targetSlot != null && currentOrder[i].itemSprite != null)
            {
                targetSlot.sprite = currentOrder[i].itemSprite;
                targetSlot.enabled = true;
                Debug.Log($"Customer {customerId} slot {i}: {currentOrder[i].itemName}");
            }
        }
    }
    
    SpriteRenderer GetOrderSlot(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0: return orderSlot1;
            case 1: return orderSlot2;
            case 2: return orderSlot3;
            default: return null;
        }
    }
    
    void ClearOrderSlots()
    {
        if (orderSlot1 != null)
        {
            orderSlot1.sprite = null;
            orderSlot1.enabled = false;
        }
        if (orderSlot2 != null)
        {
            orderSlot2.sprite = null;
            orderSlot2.enabled = false;
        }
        if (orderSlot3 != null)
        {
            orderSlot3.sprite = null;
            orderSlot3.enabled = false;
        }
    }
    
    public bool CheckOrder(Plate plate)
    {
        if (isServed)
        {
            Debug.Log($"Customer {customerId} already served");
            return false;
        }
        
        if (!hasGeneratedOrder)
        {
            Debug.Log($"Customer {customerId} hasn't generated an order yet!");
            return false;
        }
        
        if (currentOrder.Count == 0)
        {
            Debug.Log($"Customer {customerId} has no order!");
            return false;
        }
        
        string[] plateFoodItems = plate.GetPlacedFoodItems();
        int plateSauceCount = plate.GetSauceCount();
        
        Debug.Log($"Customer {customerId} checking plate with {plateFoodItems.Length} items, {plateSauceCount} sauces");
        
        int plateFriesCount = 0;
        foreach (string foodItem in plateFoodItems)
        {
            if (!string.IsNullOrEmpty(foodItem) && foodItem == "Fries")
            {
                plateFriesCount++;
            }
        }
        
        List<PlateItem> plateItems = new List<PlateItem>();
        foreach (string foodItem in plateFoodItems)
        {
            if (!string.IsNullOrEmpty(foodItem))
            {
                if (foodItem == "Fries")
                {
                    plateItems.Add(new PlateItem
                    {
                        itemName = foodItem,
                        sauceCount = plateSauceCount
                    });
                }
                else
                {
                    plateItems.Add(new PlateItem
                    {
                        itemName = foodItem,
                        sauceCount = 0
                    });
                }
            }
        }
        
        if (plateItems.Count != currentOrder.Count)
        {
            Debug.Log($"Wrong number of items! Order needs {currentOrder.Count}, plate has {plateItems.Count}");
            return false;
        }
        
        int requiredSauce = 0;
        foreach (var orderItem in currentOrder)
        {
            if (orderItem.itemName == "Fries")
            {
                requiredSauce = orderItem.sauceCount;
                break;
            }
        }
        
        if (plateFriesCount > 0 && plateSauceCount != requiredSauce)
        {
            Debug.Log($"Wrong sauce amount! Needs {requiredSauce} sauce, plate has {plateSauceCount}");
            return false;
        }
        
        List<OrderItem> remainingOrder = new List<OrderItem>(currentOrder);
        
        foreach (PlateItem plateItem in plateItems)
        {
            bool matched = false;
            
            for (int i = 0; i < remainingOrder.Count; i++)
            {
                OrderItem orderItem = remainingOrder[i];
                
                if (plateItem.itemName == orderItem.itemName)
                {
                    matched = true;
                    remainingOrder.RemoveAt(i);
                    break;
                }
            }
            
            if (!matched)
            {
                Debug.Log($"Order incorrect! {plateItem.itemName} doesn't match order requirements");
                return false;
            }
        }
        
        if (remainingOrder.Count == 0)
        {
            ServeCustomer();
            return true;
        }
        
        return false;
    }
    
    void ServeCustomer()
    {
        isServed = true;
        Debug.Log($"Customer {customerId} order completed! +30 points");
        
        // Only clear this customer's assigned plate
        if (assignedPlate != null)
        {
            assignedPlate.ClearPlate();
            Debug.Log($"Cleared plate {assignedPlate.name} for customer {customerId}");
        }
    }
    
    public bool IsAtOrderPoint()
    {
        return Vector2.Distance(transform.position, orderPoint) < 0.1f;
    }
    
    public int GetCustomerId() => customerId;
    public Plate GetAssignedPlate() => assignedPlate;
    public bool HasOrder() => currentOrder.Count > 0;
    
    private class PlateItem
    {
        public string itemName;
        public int sauceCount;
    }
}