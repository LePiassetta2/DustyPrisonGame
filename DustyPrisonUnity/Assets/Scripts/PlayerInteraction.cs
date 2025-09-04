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

    public GameObject objectViewer;
    public UIManager uiManager;

    private GameObject heldObject;
    private RaycastHit currentHit;
    private bool dot = false;
    private bool interacting = false;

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

            // Checa se o objeto tem o script Interactables
            if (hit.collider.GetComponent<Interactables>() != null)
            {
                uiManager.SetGreenDot(true);
                dotAtivo = true;
            }
        }
        else
        {
            currentHit = default;
        }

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
}