using UnityEngine;
using System.Collections.Generic;

public class CustomerManager : MonoBehaviour
{
    public static CustomerManager Instance { get; private set; }
    
    [Header("Customer Settings")]
    [SerializeField] private GameObject customerPrefab;
    
    [Header("Customer Spawn Data")]
    [SerializeField] private List<CustomerData> customers = new List<CustomerData>();
    
    [System.Serializable]
    public class CustomerData
    {
        public string customerName;
        public Vector2 entryPoint;
        public Vector2 orderPoint;
        public Vector2 exitPoint;
        public Plate assignedPlate;
        public ServingCounter servingCounter;
    }
    
    private List<Customer> activeCustomers = new List<Customer>();
    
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
        if (customerPrefab == null)
        {
            Debug.LogError("Customer prefab not assigned in CustomerManager!");
            return;
        }
        
        if (customers.Count == 0)
        {
            Debug.LogError("No customer data assigned in CustomerManager!");
            return;
        }
        
        SpawnAllCustomers();
    }
    
    void SpawnAllCustomers()
    {
        for (int i = 0; i < customers.Count; i++)
        {
            SpawnCustomer(i);
        }
    }
    
    void SpawnCustomer(int index)
    {
        CustomerData data = customers[index];
        
        if (data.assignedPlate == null)
        {
            Debug.LogError($"No plate assigned to {data.customerName}!");
            return;
        }
        
        GameObject newCustomerObj = Instantiate(customerPrefab, data.entryPoint, Quaternion.identity);
        Customer newCustomer = newCustomerObj.GetComponent<Customer>();
        
        if (newCustomer != null)
        {
            newCustomer.Initialize(data.entryPoint, data.orderPoint, data.exitPoint, index, data.servingCounter);
            newCustomer.SetAssignedPlate(data.assignedPlate);
            activeCustomers.Add(newCustomer);
            
            if (data.servingCounter != null)
            {
                data.servingCounter.SetCustomerAndPlate(newCustomer, data.assignedPlate);
            }
            
            Debug.Log($"Spawned {data.customerName} at {data.entryPoint}");
        }
        else
        {
            Debug.LogError($"Customer prefab missing Customer component!");
        }
    }
    
    public List<Customer> GetActiveCustomers()
    {
        return activeCustomers;
    }
}