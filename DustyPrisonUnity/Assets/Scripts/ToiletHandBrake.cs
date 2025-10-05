using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToiletHandBrake : MonoBehaviour
{
    [SerializeField] private Camera myCam;
    public float distancia = 4f;

    private Vector3 origem;
    private Vector3 direcao;

    public static bool isToiletViewing = false;

    void Start()
    {
        if (myCam == null)
        {
            myCam = Camera.main;
        }
    }

    // Update is called once per frame
    void Update()
    {
        origem = myCam.transform.position;
        direcao = myCam.transform.forward;
        RaycastBrake();
    }
    void RaycastBrake()
    {
        if (Physics.Raycast(origem, direcao, out RaycastHit hit, distancia))
        {
            if(hit.collider.CompareTag("Toilet"))
            {
                isToiletViewing = true;
            }
            else
            {
                isToiletViewing = false;
            }
        }
    }
}
