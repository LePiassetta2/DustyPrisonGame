using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LighterCame : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private GameObject lighterPrefab;  // Prefab do prato
    [SerializeField] private Transform spawnPoint;    // Posição onde o prato será instanciado
    [SerializeField] private string triggerName = "Ligou";

    private bool triggerAcionado = false;
    private Animator isqueiroAnimator;

    void Update()
    {
        if (!triggerAcionado && PhoneManager.numCerto == true)
        {

            triggerAcionado = true;

            GameObject isqueiro = Instantiate(lighterPrefab, spawnPoint.position, Quaternion.Euler(-90f, 0f, 0f));

            isqueiroAnimator = isqueiro.GetComponent<Animator>();

            if (isqueiroAnimator != null)
            {
                isqueiroAnimator.SetTrigger(triggerName);
                Debug.Log("🎞️ Trigger da animação acionado!");
            }
            else
            {
                Debug.LogWarning("⚠️ Nenhum Animator encontrado no prefab do prato!");
            }
            
        }
        else if (isqueiroAnimator != null)
        {
            // Verifica se a animação terminou
            AnimatorStateInfo stateInfo = isqueiroAnimator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.normalizedTime >= 1f && !isqueiroAnimator.IsInTransition(0))
            {
                // Desativa o Animator e o script
                isqueiroAnimator.enabled = false;
                enabled = false;
                Debug.Log("🎬 Animação finalizada — Animator e script desativados!");
            }
        }
    }
}
