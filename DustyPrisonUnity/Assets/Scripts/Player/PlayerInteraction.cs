using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera myCam;
    [SerializeField] private float distancia = 10f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotateSpeed = 5f;
    [SerializeField] private GameObject cellphone;
    [SerializeField] private Look lookScript;

    public GameObject objectViewer;
    public UIManager uiManager;


    private GameObject heldObject;
    private RaycastHit currentHit;
    private Outline lastOutline;
    private bool dot = false;
    private bool interacting = false;
    private bool celularAtivo;

    private Vector3 origem;
    private Vector3 direcao;

    void Start()
    {
        if (myCam == null)
        {
            myCam = Camera.main;
        }
    }

    void Update()
    {
        origem = myCam.transform.position;
        direcao = myCam.transform.forward;

        Interact();

        if (heldObject != null)
        {
            // Move até o objectViewer
            heldObject.transform.position = Vector3.Lerp(
                heldObject.transform.position,
                objectViewer.transform.position,
                Time.deltaTime * moveSpeed
            );

            // Rotação fixa +90° no eixo Y
            Quaternion targetRotation = objectViewer.transform.rotation * Quaternion.Euler(0, 90, 0);
            heldObject.transform.rotation = Quaternion.Slerp(
                heldObject.transform.rotation,
                targetRotation,
                Time.deltaTime * rotateSpeed
            );
        }
    }

    void Interact()
    {
    bool dotAtivo = false;

    if (Physics.Raycast(origem, direcao, out RaycastHit hit, distancia))
    {
        currentHit = hit;

        Interactables interact = hit.collider.GetComponent<Interactables>();

        if (interact != null)
        {
            dotAtivo = true;

            // Pega ou cria outline
            Outline outline = hit.collider.GetComponent<Outline>();
            if (outline == null)
            {
                outline = hit.collider.gameObject.AddComponent<Outline>();
                outline.OutlineColor = Color.green;
                outline.OutlineWidth = 10.0f;
            }
            if (heldObject != null)
            {
                outline.OutlineColor = Color.red;
            } else{outline.OutlineColor = Color.green;}
            

            outline.enabled = true;

            // Se mudou de objeto, desliga o anterior
            if (lastOutline != null && lastOutline != outline)
                lastOutline.enabled = false;

            lastOutline = outline;
        }
        else
        {
            // Se olhou pra algo sem Interactables
            if (lastOutline != null)
            {
                lastOutline.enabled = false;
                lastOutline = null;
            }
        }
    }
    else
    {
        currentHit = default;

        // Se não bateu em nada, desliga o último
        if (lastOutline != null)
        {
            lastOutline.enabled = false;
            lastOutline = null;
        }
    }

    // Atualiza o ponto verde na UI apenas se mudar de estado
    if (dot != dotAtivo)
    {
        uiManager.SetGreenDot(dotAtivo);
        dot = dotAtivo;
    }
}

    public void OnPickUpEvent(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (!interacting && currentHit.collider != null)
        {
            Interactables interactable = currentHit.collider.GetComponent<Interactables>();
            if (interactable != null)
            {
                heldObject = currentHit.collider.gameObject;
                interacting = true;

                // 🔹 Desativa física
                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                    rb.useGravity = false;
                }

                // 🔹 Desativa collider
                Collider objCollider = heldObject.GetComponent<Collider>();
                if (objCollider != null)
                    objCollider.enabled = false;
            }
        }
    }

    public void OnDropEvent(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (heldObject != null)
        {
            // 🔹 Reativa física
            Rigidbody rb = heldObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }

            // 🔹 Reativa collider
            Collider objCollider = heldObject.GetComponent<Collider>();
            if (objCollider != null)
                objCollider.enabled = true;

            heldObject = null;
            interacting = false;
        }
    }
   public void OnEquipEvent(InputAction.CallbackContext context)
    {
        if(heldObject != null && heldObject.GetComponent<Equippable>() != null)
        {
            Inventory.inventoryItems.Add(heldObject.name);
            Destroy(heldObject);

            // Limpa a referência para poder pegar novos itens
            heldObject = null;
            interacting = false;
        }
    }
    
    public void OnCellphoneEvent(InputAction.CallbackContext context)
    {
        if (context.performed)
    {
        celularAtivo = !celularAtivo;

        // Ativa/desativa celular
        cellphone.SetActive(celularAtivo);

        // Ativa/desativa o script de câmera
        lookScript.enabled = !celularAtivo;

        // Trava/destrava o cursor
        if (celularAtivo)
        {
            Cursor.lockState = CursorLockMode.None;   // libera o cursor
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked; // trava o cursor no centro
        }
    }
    }

}