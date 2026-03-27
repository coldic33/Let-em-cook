using UnityEngine;

public class ServingCounter : MonoBehaviour
{
    [SerializeField] private Plate plate;
    [SerializeField] private Customer customer;
    [SerializeField] private KeyCode serveKey = KeyCode.K;
    
    private bool isPlayerNear = false;
    
    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive())
            return;
        
        // Only serve if player is near THIS counter
        if (isPlayerNear && Input.GetKeyDown(serveKey))
        {
            Serve();
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            Debug.Log($"Player near {gameObject.name}");
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            Debug.Log($"Player left {gameObject.name}");
        }
    }
    
    public void SetCustomerAndPlate(Customer newCustomer, Plate newPlate)
    {
        customer = newCustomer;
        plate = newPlate;
        Debug.Log($"Serving counter {gameObject.name} assigned to customer {customer?.GetCustomerId()} with plate {plate?.name}");
    }
    
    public void Serve()
    {
        if (customer == null)
        {
            Debug.Log($"Serving counter {gameObject.name}: No customer assigned!");
            return;
        }
        
        if (plate == null)
        {
            Debug.Log($"Serving counter {gameObject.name}: No plate assigned!");
            return;
        }
        
        if (!plate.HasAnyItems())
        {
            Debug.Log($"Serving counter {gameObject.name}: No items on plate!");
            return;
        }
        
        if (!customer.IsAtOrderPoint())
        {
            Debug.Log($"Customer {customer.GetCustomerId()} is not at order point yet!");
            return;
        }
        
        Debug.Log($"=== Serving counter {gameObject.name} serving customer {customer.GetCustomerId()} ===");
        
        bool orderCorrect = customer.CheckOrder(plate);
        
        if (orderCorrect)
        {
            Debug.Log($"Order correct for customer {customer.GetCustomerId()}! +30 points");
            GameManager.Instance.OnCorrectServing();
        }
        else
        {
            Debug.Log($"Order wrong for customer {customer.GetCustomerId()}! -15 points");
            GameManager.Instance.OnWrongServing();
            plate.ClearPlate();
        }
    }
}