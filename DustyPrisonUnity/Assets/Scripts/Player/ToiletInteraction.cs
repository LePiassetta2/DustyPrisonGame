using System.Collections;
using UnityEngine;
using TMPro;

public class ToiletInteraction : MonoBehaviour
{
    [SerializeField] private GameObject fixedToilet;
    [SerializeField] private GameObject brokenToilet; 
    [SerializeField] public TextMeshProUGUI timerEncanador;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float tempoInicial = 10f; // tempo de conserto
    [SerializeField] private GameObject porta; // porta a ser aberta

    public NpcMove encanador;

    private bool timerRodando = false;      
    private bool timerReiniciado = false;   

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Toilet") && CompareTag("Metal") && !timerRodando)
        {
            fixedToilet.SetActive(false);
            brokenToilet.SetActive(true);

            timerEncanador.text = "O ENCANADOR VIRÁ EM:";
            StartCoroutine(TimerCorrecao());
            timerRodando = true;
        }
    }

    private IEnumerator TimerCorrecao()
    {
        float tempoRestante = tempoInicial;

        // Contagem do primeiro timer
        while (tempoRestante > 0)
        {
            int minutos = Mathf.FloorToInt(tempoRestante / 60);
            int segundos = Mathf.FloorToInt(tempoRestante % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutos, segundos);

            tempoRestante -= Time.deltaTime;
            yield return null;
        }

        Debug.Log("VAI VOLTAR");
        encanador.IdaEncanador();

        timerText.text = "   ";
        timerEncanador.text = "  ";

        AbrirPorta();
        FecharPorta();

        yield return new WaitForSeconds(2f);

        // reinicia o timer apenas uma vez por quebra
        if (!timerReiniciado)
        {
            timerReiniciado = true;
            timerEncanador.text = "O ENCANADOR IRÁ EM:";

            tempoRestante = tempoInicial;
            while (tempoRestante > 0)
            {
                int minutos = Mathf.FloorToInt(tempoRestante / 60);
                int segundos = Mathf.FloorToInt(tempoRestante % 60);
                timerText.text = string.Format("{0:00}:{1:00}", minutos, segundos);

                tempoRestante -= Time.deltaTime;
                yield return null;
            }

            // Finaliza o segundo timer: troca os vasos
            fixedToilet.SetActive(true);
            brokenToilet.SetActive(false);
            encanador.ConsertoFinalizado();

            AbrirPorta();
            FecharPorta();
 

            timerText.text = "   ";
            timerEncanador.text = "  ";

            // 🔄 Libera para que o jogador possa quebrar a privada de novo
            timerRodando = false;
            timerReiniciado = false;
        }
    }

    private void AbrirPorta()
    {
        if (porta != null)
        {
            Animator anim = porta.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetTrigger("Abrir");
            }
        }
    }
    private void FecharPorta()
    {
        if (porta != null)
        {
            Animator anim = porta.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetTrigger("Fechar");
            }
        }
    }
}