using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public static List<string> inventoryItems = new List<string>();

    [Header("Prefabs de Itens")]
    [SerializeField] private GameObject poster;
    [SerializeField] private GameObject bedBar;
    [SerializeField] private GameObject lighter; // ✅ Novo item (slot 3)

    [Header("Slot de Mão")]
    [SerializeField] private Transform handSlot;

    private GameObject currentItem;
    private bool isHanding = false;

    public static bool isHandingBar = false;

    private Animator playerAnimator;
    public UIManager uiManager;

    private void Awake()
    {
        // Garante que o jogador tem um Animator
        playerAnimator = GetComponent<Animator>();
        //f (playerAnimator == null)
        //  Debug.LogWarning("Nenhum Animator encontrado no jogador!");
    }
    void Update()
    {
        Verify();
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
            print("funcionou");
        }
        else if (keyPressed == "2" && inventoryItems.Contains("BedBar"))
        {
            prefab = bedBar;
        }
        else if (keyPressed == "3" && inventoryItems.Contains("Lighter(Clone)")) // ✅ Novo slot
        {
            prefab = lighter;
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
            // Se for o isqueiro, avisa o RiceThrower
            if (currentItem == lighter)
            {
                RiceThrower thrower = FindObjectOfType<RiceThrower>();
                if (thrower != null)
                    thrower.SetLighterActive(false);
            }

            Destroy(currentItem);
            currentItem = null;
        }

        isHanding = false;
        isHandingBar = false;

        Debug.Log("Item dropado.");
    }

    private void EquipItem(GameObject prefab)
    {
        // Destroi item anterior (se tiver)
        if (currentItem != null)
            Destroy(currentItem);

        // Instancia o novo item na mão
        currentItem = Instantiate(prefab, handSlot.position, handSlot.rotation * Quaternion.Euler(0, -180, 0), handSlot);
        currentItem.transform.localPosition = Vector3.zero;
        currentItem.transform.localRotation = Quaternion.identity;

        Rigidbody rb = currentItem.GetComponent<Rigidbody>();
        if (rb != null)
            rb.detectCollisions = false;

        isHanding = true;



        // Se for a BedBar, ativa a flag e configura o Animator
        if (prefab == bedBar)
        {
            isHandingBar = true;

            BedBarSwing swing = currentItem.GetComponent<BedBarSwing>();
            if (swing != null)
            {
                swing.SetAnimatorReference(playerAnimator); // passa o Animator do player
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

        // ✅ Se for o isqueiro, avisa o RiceThrower
        if (prefab == lighter)
        {
            RiceThrower thrower = FindObjectOfType<RiceThrower>();
            if (thrower != null)
                thrower.SetLighterActive(true);
        }

        
    }

    public void Verify()
    {
        if (inventoryItems.Contains("Poster"))
        {
            uiManager.ShowPosterButton();
        }
        if (inventoryItems.Contains("Lighter(Clone)"))
        {
            uiManager.ShowLighterButton();
        }
        if (inventoryItems.Contains("BedBar"))
        {
            uiManager.ShowBarButton();
        }
        if (inventoryItems.Contains("Celular"))
        {
            uiManager.ShowCellButton();
        }
        
    }
}
