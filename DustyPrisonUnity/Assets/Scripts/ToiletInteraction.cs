using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ToiletInteraction : MonoBehaviour
{
   [SerializeField] private GameObject objetoParaDesativar;
   [SerializeField] private GameObject objetoParaAtivar; 
   [SerializeField] public GameObject timerEncanador;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float tempoInicial = 5f; // tempo em segundos

    private float tempoRestante;
    private bool rodando = false;

    private void Update()
    {
        if (rodando)
        {
            if (tempoRestante > 0)
            {
                tempoRestante -= Time.deltaTime;

                int minutos = Mathf.FloorToInt(tempoRestante / 60);
                int segundos = Mathf.FloorToInt(tempoRestante % 60);
                timerText.text = string.Format("{0:00}:{1:00}", minutos, segundos);
            }
            else
            {
                tempoRestante = 0;
                timerText.text = "00:00";
                rodando = false;
                timerEncanador.SetActive(false);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Toilet") && CompareTag("Metal"))
        {
            objetoParaDesativar.SetActive(false);
            objetoParaAtivar.SetActive(true);
            timerEncanador.SetActive(true);
            tempoRestante = tempoInicial;
            rodando = true;
        }
    }

}
