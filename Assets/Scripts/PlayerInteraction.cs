using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    
    private Collider2D handCollider;
    private Interactable currentInteractable;
    private RubbishBin currentBin;
    private FriesFryer currentFryer;
    private Table currentTable;
    private Cooker currentCooker;
    private Plate currentPlate;
    
    void Start()
    {
        handCollider = GetComponent<Collider2D>();
        
        if (handCollider == null)
        {
            Debug.LogError("No Collider2D found on hand object!");
        }
    }
    
    void Update()
    {
        // Check if game is active
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive())
            return;
        
        if (Input.GetKeyDown(interactKey))
        {
            TryInteract();
        }
    }
    
    void TryInteract()
    {
        if (currentPlate != null)
        {
            currentPlate.Interact();
        }
        else if (currentCooker != null)
        {
            currentCooker.Interact();
        }
        else if (currentTable != null)
        {
            currentTable.Interact();
        }
        else if (currentBin != null)
        {
            currentBin.Interact();
        }
        else if (currentFryer != null)
        {
            currentFryer.Interact();
        }
        else if (currentInteractable != null)
        {
            currentInteractable.Interact();
        }
        else
        {
            Debug.Log("Nothing to interact with");
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        Plate plate = other.GetComponent<Plate>();
        if (plate != null)
        {
            currentPlate = plate;
            Debug.Log("Press E to use plate");
            return;
        }
        
        Cooker cooker = other.GetComponent<Cooker>();
        if (cooker != null)
        {
            currentCooker = cooker;
            Debug.Log("Press E to use cooker");
            return;
        }
        
        Table table = other.GetComponent<Table>();
        if (table != null)
        {
            currentTable = table;
            Debug.Log($"Press E to {(currentTable.HasItem() ? "pick up from" : "place on")} table");
            return;
        }
        
        FriesFryer fryer = other.GetComponent<FriesFryer>();
        if (fryer != null)
        {
            currentFryer = fryer;
            Debug.Log("Press E to use fryer");
            return;
        }
        
        RubbishBin bin = other.GetComponent<RubbishBin>();
        if (bin != null)
        {
            if (currentBin != null) currentBin.OnHandExit();
            currentBin = bin;
            currentBin.OnHandEnter();
            Debug.Log("Press E to use bin");
            return;
        }
        
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable != null)
        {
            currentInteractable = interactable;
            Debug.Log($"Press E to get the item");
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        Plate plate = other.GetComponent<Plate>();
        if (plate != null && currentPlate == plate)
        {
            currentPlate = null;
            return;
        }
        
        Cooker cooker = other.GetComponent<Cooker>();
        if (cooker != null && currentCooker == cooker)
        {
            currentCooker = null;
            return;
        }
        
        Table table = other.GetComponent<Table>();
        if (table != null && currentTable == table)
        {
            currentTable = null;
            return;
        }
        
        FriesFryer fryer = other.GetComponent<FriesFryer>();
        if (fryer != null && currentFryer == fryer)
        {
            currentFryer = null;
            return;
        }
        
        RubbishBin bin = other.GetComponent<RubbishBin>();
        if (bin != null && currentBin == bin)
        {
            currentBin.OnHandExit();
            currentBin = null;
            return;
        }
        
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable != null && currentInteractable == interactable)
        {
            currentInteractable = null;
        }
    }
}