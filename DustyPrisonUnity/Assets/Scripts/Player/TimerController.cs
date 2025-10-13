using System.Collections;
using UnityEngine;
using TMPro;

public class TimerController : MonoBehaviour
{
    [SerializeField] private float tempoInicial = 2f;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI timerEncanador;

    [SerializeField] private NpcMove encanador;
    [SerializeField] private ToiletInteraction bar;
    [SerializeField] private PortaController porta;

    private bool timerRodando = false;
    private bool podeRodar;

    public void IniciarTimer()
    {
        if (!timerRodando)
        {
            StartCoroutine(TimerCorrecao());
            timerRodando = true;
        }
    }

    private IEnumerator TimerCorrecao()
    {
        // PRIMEIRO TIMER: chegada do encanador
        yield return StartCoroutine(ExecutarTimer("O ENCANADOR VIRÁ EM:"));
        encanador.IdaEncanador();
        porta.Abrir();
        porta.Fechar();
        

        yield return new WaitForSeconds(2f);

        // SEGUNDO TIMER: conserto
        yield return StartCoroutine(ExecutarTimer("O ENCANADOR IRÁ EM:"));
        encanador.VoltaEncanador();
        porta.Abrir();
        porta.Fechar();
        bar.ConsertarToilet();

        // libera novamente
        timerRodando = false;
    }

    private IEnumerator ExecutarTimer(string mensagem)
    {
        float tempoRestante = tempoInicial;
        timerEncanador.text = mensagem;

        while (tempoRestante > 0)
        {
            int minutos = Mathf.FloorToInt(tempoRestante / 60);
            int segundos = Mathf.FloorToInt(tempoRestante % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutos, segundos);

            tempoRestante -= Time.deltaTime;
            yield return null;
        }

        timerText.text = "";
        timerEncanador.text = "";
    }
}