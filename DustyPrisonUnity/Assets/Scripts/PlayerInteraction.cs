
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera myCam;
    [SerializeField] private float distancia = 10f;

    private Vector3 origem;

        // Direção do raio: para frente da câmera
    private Vector3 direcao;

    public UIManager uiManager;

    private bool dot = false;

    void Start()
    {
        if (myCam == null)
        {
            myCam = Camera.main; // pega a câmera principal se não tiver setado
        }
    }

    void Update()
    {
        // Origem do raio: posição da câmera
        origem = myCam.transform.position;

        // Direção do raio: para frente da câmera
        direcao = myCam.transform.forward;

      
        Interact();
            
         
    }
    void Interact()
    {
        bool dotAtivo = false;
        if (Physics.Raycast(origem, direcao, out RaycastHit hit, distancia))
        {   
                if (hit.collider.CompareTag("Poster"))
                {
                    //Debug.Log("Acertou: " + hit.collider.name);
                    uiManager.SetGreenDot(true);
                    dotAtivo = true;
                }
                
        }

        if (dot != dotAtivo)
        {
            uiManager.SetGreenDot(dotAtivo);
            dot = dotAtivo;
        }
    }
}
