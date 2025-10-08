using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;
using FMOD.Studio;


public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera myCam;
    [SerializeField] private float distancia = 5f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotateSpeed = 5f;
    [SerializeField] private GameObject cellphone;
    [SerializeField] private Look lookScript;
    [SerializeField] private EventReference PickupSound;

    public GameObject objectViewer;
    public UIManager uiManager;

    private GameObject heldObject;
    private RaycastHit currentHit;
    private Outline lastOutline;
    private bool dot = false;
    private bool interacting = false;
    private bool celularAtivo;
    public static bool isToiletViewing = false;
    [SerializeField] private GameObject textBedBar;
    [SerializeField] private GameObject textComida;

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

        HeldObjectVerify();

        if (heldObject != null)
        {
            // Só move se o objeto for grabable
            Interactables interactable = heldObject.GetComponent<Interactables>();
            if (interactable != null && interactable.grabable)
            {
                // Move até o objectViewer
                heldObject.transform.position = Vector3.Lerp(
                    heldObject.transform.position,
                    objectViewer.transform.position,
                    Time.deltaTime * moveSpeed
                );
                Quaternion targetRotation;


                if ( heldObject.CompareTag("Plate"))
                {
                    textComida.SetActive(false);
                    targetRotation = objectViewer.transform.rotation * Quaternion.Euler(-90, 90, 0);
                }else if (heldObject.CompareTag("Poster") )
                {
                    targetRotation = objectViewer.transform.rotation * Quaternion.Euler(0, 90, 0);
                }
                else
                {
                    // Rotação normal pros outros objetos
                    targetRotation = objectViewer.transform.rotation;
                }
                heldObject.transform.rotation = Quaternion.Slerp(
                    heldObject.transform.rotation,
                    targetRotation,
                    Time.deltaTime * rotateSpeed
                );

                uiManager.ShowDropButton();
                uiManager.ShowEquipButton(true);
            }
        }
    }

    void Interact()
    {
        bool dotAtivo = false;
        int layerMask = ~LayerMask.GetMask("Ignore Raycast");

        if (Physics.Raycast(origem, direcao, out RaycastHit hit, distancia, layerMask))
        {
            currentHit = hit;

            if (hit.collider.CompareTag("Toilet"))
            {
                isToiletViewing = true;
            }
            else
            {
                isToiletViewing = false;
            }

            Interactables interact = hit.collider.GetComponent<Interactables>();

            if (interact != null)
            {
                dotAtivo = true;

                // Pega ou cria outline
                Outline outline = hit.collider.GetComponent<Outline>();
                if (outline == null)
                {
                    outline = hit.collider.gameObject.AddComponent<Outline>();
                    outline.OutlineWidth = 2f;
                }

                // Cor do outline dependendo do estado
                outline.OutlineColor = heldObject != null ? Color.red : Color.green;
                outline.enabled = true;

                // Se mudou de objeto, desliga o anterior
                if (lastOutline != null && lastOutline != outline)
                    lastOutline.enabled = false;

                lastOutline = outline;
            }
            else
            {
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

            if (lastOutline != null)
            {
                lastOutline.enabled = false;
                lastOutline = null;
            }

        }

        // Atualiza o ponto verde na UI apenas se houver Interactable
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

            // Só pega se for grabable
            if (interactable != null && interactable.grabable)
            {


                heldObject = currentHit.collider.gameObject;
                interacting = true;

                RuntimeManager.PlayOneShot(PickupSound, transform.position);

                // Desativa física
                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                    rb.useGravity = false;
                }

                // Desativa collider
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
            uiManager.ShowPickButton();
            uiManager.ShowEquipButton(false);
            

            Rigidbody rb = heldObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }

            Collider objCollider = heldObject.GetComponent<Collider>();
            if (objCollider != null)
                objCollider.enabled = true;

            heldObject = null;
            interacting = false;

        }
    }

    public void OnEquipEvent(InputAction.CallbackContext context)
    {
        if (heldObject != null && heldObject.GetComponent<Equippable>() != null)
        {
            Inventory.inventoryItems.Add(heldObject.name);
            PhoneManager.haveCellPhone.Add(heldObject.name);
            Destroy(heldObject);

            heldObject = null;
            interacting = false;
            uiManager.ShowPickButton();
            uiManager.ShowEquipButton(false);
        }
    }

    public void HeldObjectVerify()
    {
        if (heldObject == null)
        {
            textBedBar.SetActive(false);
            return;
        }

        if (heldObject.CompareTag("Metal"))
        {
            textBedBar.SetActive(true);
        }
        else
        {
            textBedBar.SetActive(false);
        }
    }

}