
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
    private bool canDebug = false;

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
        if (Physics.Raycast(origem, direcao, out RaycastHit hit, distancia))
        {   
                if (hit.collider.CompareTag("Poster"))
                {
                    if(canDebug == false)
                    {
                        Debug.Log("Acertou: " + hit.collider.name);
                    }
                        canDebug = true;
                }else{
                    canDebug = false;
                }
        }
    }
}
