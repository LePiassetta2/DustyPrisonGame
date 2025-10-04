using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;
using System.Collections;

public class RiceThrower : MonoBehaviour
{
    [SerializeField] private ParticleSystem flourEffect;
    [SerializeField] private EventReference flourSound;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float particleDelay = 0.77f; // atraso antes das partículas

    private bool isPlaying = false;
    private Coroutine currentRoutine;

    public void OnThrowRice(InputAction.CallbackContext context)
    {
        if (context.performed && !isPlaying) 
        {
            isPlaying = true;

            // 🔊 toca o som imediatamente
            if (!flourSound.IsNull)
                RuntimeManager.PlayOneShot(flourSound, transform.position);

            // Garante que nunca roda duas coroutines ao mesmo tempo
            if (currentRoutine != null)
                StopCoroutine(currentRoutine);

            currentRoutine = StartCoroutine(PlayParticlesWithDelay());
        }
    }

    private IEnumerator PlayParticlesWithDelay()
    {
        yield return new WaitForSeconds(particleDelay);

        if (flourEffect != null)
        {
            Transform directionSource = playerCamera != null ? playerCamera.transform : transform;

            flourEffect.transform.position = directionSource.position + directionSource.forward * 1f + directionSource.up * -0.4f;
            flourEffect.transform.rotation = directionSource.rotation;

            flourEffect.Clear(true); // limpa buffer
            flourEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            flourEffect.Play();
        }

        // espera a duração real do sistema de partículas
        yield return new WaitForSeconds(flourEffect.main.duration);

        isPlaying = false;
        currentRoutine = null;
    }
}
