using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public static List<string> inventoryItems = new List<string>();

    [Header("Prefabs de Itens")]
    [SerializeField] private GameObject poster;
    [SerializeField] private GameObject bedBar;

    [Header("Slot de Mão")]
    [SerializeField] private Transform handSlot;

    private GameObject currentItem;
    private bool isHanding = false;

    public static bool isHandingBar = false;

    private Animator playerAnimator;

    private void Awake()
    {
        // Garante que o jogador tem um Animator
        playerAnimator = GetComponent<Animator>();
        if (playerAnimator == null)
            Debug.LogWarning("Nenhum Animator encontrado no jogador!");
    }

    // Chamado pelo Input System
    public void OnHandlingEvent(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        string keyPressed = context.control.name;
        GameObject prefab = null;

        // Escolhe o item com base na tecla pressionada
        if (keyPressed == "1" && inventoryItems.Contains("Poster"))
        {
            prefab = poster;
        }
        else if (keyPressed == "2" && inventoryItems.Contains("BedBar"))
        {
            prefab = bedBar;
        }

        if (prefab == null)
            return;

        // Alterna entre equipar e soltar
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
            Destroy(currentItem);
            currentItem = null;
        }

        isHanding = false;
        isHandingBar = false;

        Debug.Log("Item dropado.");
    }

    private void EquipItem(GameObject prefab)
    {
        // Destroi item anterior
        if (currentItem != null)
            Destroy(currentItem);

        // Instancia o novo item na mão
        currentItem = Instantiate(prefab, handSlot.position, handSlot.rotation, handSlot);
        currentItem.transform.localPosition = Vector3.zero;
        currentItem.transform.localRotation = Quaternion.identity;

        Rigidbody rb = currentItem.GetComponent<Rigidbody>();
        if (rb != null)
            rb.detectCollisions = false;

        isHanding = true;

        // Se for a BedBar, configura o script dela
        if (prefab == bedBar)
        {
            isHandingBar = true;

            BedBarSwing swing = currentItem.GetComponent<BedBarSwing>();
            if (swing != null)
            {
                swing.SetAnimatorReference(playerAnimator); // passa o Animator do player
                swing.RegisterInputEvents(); // registra o input de ataque
                Debug.Log("BedBar equipada e inputs conectados!");
            }
            else
            {
                Debug.LogWarning("BedBarSwing não encontrado no prefab da BedBar!");
            }
        }
        else
        {
            isHandingBar = false;
        }
    }
}
