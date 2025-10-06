using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCame : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private GameObject platePrefab;  // Prefab do prato
    [SerializeField] private Transform spawnPoint;    // Posição onde o prato será instanciado
    [SerializeField] private string triggerName = "DeuTempo";

    private float tempoRestante;
    private bool triggerAcionado = false;
    private Animator pratoAnimator;

    void Start()
    {
        // Sorteia um tempo entre 0.1 e 0.2 minutos (convertido para segundos)
        tempoRestante = Random.Range(0.1f * 60f, 0.1f * 60f);
        Debug.Log("⏳ Tempo sorteado: " + tempoRestante / 60f + " min");
    }

    void Update()
    {
        if (!triggerAcionado)
        {
            // Conta o tempo
            tempoRestante -= Time.deltaTime;

            if (tempoRestante <= 0)
            {
                triggerAcionado = true;
                Debug.Log("⏰ Tempo acabou! Instanciando prato...");

                // Instancia o prato com a rotação correta (90° no eixo X)
                GameObject prato = Instantiate(platePrefab, spawnPoint.position, Quaternion.Euler(-90f, 0f, 0f));

                // Pega o Animator do prato instanciado
                pratoAnimator = prato.GetComponent<Animator>();

                if (pratoAnimator != null)
                {
                    pratoAnimator.SetTrigger(triggerName);
                    Debug.Log("🎞️ Trigger da animação acionado!");
                }
                else
                {
                    Debug.LogWarning("⚠️ Nenhum Animator encontrado no prefab do prato!");
                }
            }
        }
        else if (pratoAnimator != null)
        {
            // Verifica se a animação terminou
            AnimatorStateInfo stateInfo = pratoAnimator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.normalizedTime >= 1f && !pratoAnimator.IsInTransition(0))
            {
                // Desativa o Animator e o script
                pratoAnimator.enabled = false;
                enabled = false;
                Debug.Log("🎬 Animação finalizada — Animator e script desativados!");
            }
        }
    }
}
