using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TakeRice : MonoBehaviour
{
    [SerializeField] private Camera myCam;
    [SerializeField] private GameObject emptyBowl;
    [SerializeField] private float distancia = 5f;
    public static bool takeRice = false;
    public UIManager uiManager;
    

    void Start()
    {
        if (myCam == null)
            myCam = Camera.main;
    }

    // Chamado pelo Input Action
    public void OnRiceEvent(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;
            Debug.Log("OnRiceEvent chamado");


        RaycastHit hit;
        Vector3 origem = myCam.transform.position;
        Vector3 direcao = myCam.transform.forward;

        if (Physics.Raycast(origem, direcao, out hit, distancia))
        {
            GameObject objetoAtingido = hit.collider.gameObject;

            // Só pega objetos com a tag "Rice"
            
            if (objetoAtingido.CompareTag("Rice"))
            {
                // Destroi o arroz original
                Destroy(objetoAtingido);
                Vector3 posicao = objetoAtingido.transform.position;

                // Destroi o arroz original
                Destroy(objetoAtingido);

                // Instancia a tigela em pé com rotação fixa
                if (emptyBowl != null)
                {
                    Quaternion rotacaoFixa = Quaternion.Euler(0f, 0f, 0f);
                    Instantiate(emptyBowl, posicao, rotacaoFixa);
                    takeRice = true;
                    uiManager.ShowRiceButton();
                }
            }
        }
    }
}