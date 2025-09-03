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

    private Vector3 origem;
    private Vector3 direcao;

    // Guardar transform original do objeto
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    // Controle do estado
    private bool returning = false; // se o objeto está voltando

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

        if (heldObject != null && !returning)
        {
            // Move até o objectViewer
            heldObject.transform.position = Vector3.Lerp(
                heldObject.transform.position,
                objectViewer.transform.position,
                Time.deltaTime * moveSpeed
            );

            heldObject.transform.rotation = Quaternion.Slerp(
                heldObject.transform.rotation,
                objectViewer.transform.rotation,
                Time.deltaTime * rotateSpeed
            );
        }
        else if (heldObject != null && returning)
        {
            // Volta para a posição original
            heldObject.transform.position = Vector3.Lerp(
                heldObject.transform.position,
                originalPosition,
                Time.deltaTime * moveSpeed
            );

            heldObject.transform.rotation = Quaternion.Slerp(
                heldObject.transform.rotation,
                originalRotation,
                Time.deltaTime * rotateSpeed
            );

            // Checa se já chegou perto do original
            if (Vector3.Distance(heldObject.transform.position, originalPosition) < 0.01f &&
                Quaternion.Angle(heldObject.transform.rotation, originalRotation) < 1f)
            {
                heldObject.transform.position = originalPosition;
                heldObject.transform.rotation = originalRotation;
                heldObject = null; // solta de vez
                returning = false;
            }
        }
    }

    void Interact()
    {
        bool dotAtivo = false;

        if (Physics.Raycast(origem, direcao, out RaycastHit hit, distancia))
        {
            currentHit = hit;

            if (hit.collider.CompareTag("Poster"))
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



        // Se o raycast acertou um Poster
        if (currentHit.collider != null && currentHit.collider.CompareTag("Poster"))
        {
            heldObject = currentHit.collider.gameObject;

            // Salva a posição e rotação originais
            originalPosition = heldObject.transform.position;
            originalRotation = heldObject.transform.rotation;
        }
    }
    public void OnDropEvent(InputAction.CallbackContext context)
    {
                // Se já tem objeto segurado -> solta e volta
        if (heldObject != null && !returning)
        {
            returning = true; // começa a animação de volta
            return;
        }
    }
}