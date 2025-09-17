using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class ToiletInteraction : MonoBehaviour
{
   [SerializeField] private GameObject fixedToilet;
   [SerializeField] private GameObject brokenToilet; 
   [SerializeField] public GameObject timerEncanador;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float tempoInicial = 5f; // tempo em segundos

    public NpcMove encanador;

    private float tempoRestante;
    private bool rodando = false;
    private bool finish;


    private void Update()
    {
        

        if (rodando)
        {
            if (tempoRestante >= 1)
            {
                tempoRestante -= Time.deltaTime;

                int minutos = Mathf.FloorToInt(tempoRestante / 60);
                int segundos = Mathf.FloorToInt(tempoRestante % 60);
                timerText.text = string.Format("{0:00}:{1:00}", minutos, segundos);
            }
            else
            {
                timerText.text = "00:00";
                timerEncanador.SetActive(false);
                rodando = false;
                
                encanador.IdaEncanador();

            }
            
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Toilet") && CompareTag("Metal"))
        {
            fixedToilet.SetActive(false);
            brokenToilet.SetActive(true);
            timerEncanador.SetActive(true);
            tempoRestante = tempoInicial;
            rodando = true;
        }
    }

}
