using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public static List<string> inventoryItems = new List<string>();
    

    
    [SerializeField] private GameObject poster;
    [SerializeField] private GameObject bedBar;

    
    [SerializeField] private Transform handSlot;

    private GameObject currentItem;
    private bool isHanding = false;
    public UIManager uiManager;

    void Update()
    {
        inventoryCheck();
        
    }

    // Mostra itens do inventário no console (só debug)
    void inventoryCheck()
    {

        if (Input.GetKeyUp(KeyCode.K))
        {
            foreach (string nome in inventoryItems)
            {
                Debug.Log(nome);
            }
        }
        
    }

    // Chamado pelo Input System
    public void OnHandlingEvent(InputAction.CallbackContext context)
{
    if (!context.performed) return;

    string keyPressed = context.control.name;
    GameObject prefab = null;

    if (keyPressed == "1" && inventoryItems.Contains("Poster"))
        prefab = poster;
    else if (keyPressed == "2" && inventoryItems.Contains("BedBar"))
        prefab = bedBar;


    if (prefab == null) return;

  
    if (isHanding)
    {
        DropItem();
    }
    
    else
    {
        EquipItem(prefab);
    }
}

private void DropItem()
{
    if (currentItem != null)
    {
        currentItem.SetActive(false);
        Destroy(currentItem); 
        Debug.Log("Fiz ALguma Coisa");
        currentItem = null;
    }
    isHanding = false;
}

private void EquipItem(GameObject prefab)
{
    
    if (currentItem != null)
        
        Destroy(currentItem);
    

    currentItem = Instantiate(prefab, handSlot.position, handSlot.rotation, handSlot);
    currentItem.transform.localPosition = Vector3.zero;
    currentItem.transform.localRotation = Quaternion.identity;

    Rigidbody rb = currentItem.GetComponent<Rigidbody>();
    if (rb != null)
    {
        
        rb.detectCollisions = false;
    }
    

    isHanding = true;


    if (prefab.name == "Celular")
    {
        uiManager.ShowCellButton();
    }
}   
}
