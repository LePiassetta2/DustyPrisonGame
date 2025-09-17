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

        // Decide qual prefab instanciar
        if (keyPressed == "1" && inventoryItems.Contains("Poster"))
        {
            prefab = poster;
        }
        else if (keyPressed == "2" && inventoryItems.Contains("bedBar"))
        {
            prefab = bedBar;
        }

        if (prefab != null)
        {
            EquipItem(prefab);
        }
    }

    // Instancia item na mão
    private void EquipItem(GameObject prefab)
    {
        // Destroi item atual, se existir
        if (currentItem != null)
        {
            Destroy(currentItem);
        }

        // Instancia novo item como filho do handSlot
        currentItem = Instantiate(prefab, handSlot.position, handSlot.rotation, handSlot);

        // Zera posição/rotação local pra alinhar ao slot
        currentItem.transform.localPosition = Vector3.zero;
        currentItem.transform.localRotation = Quaternion.identity;

        // Remove física (se existir)
        Rigidbody rb = currentItem.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }
    }
}
