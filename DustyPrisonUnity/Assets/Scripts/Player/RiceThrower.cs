using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;
using System.Collections;

public class RiceThrower : MonoBehaviour
{
    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem flourEffect;
    [SerializeField] private ParticleSystem explosionEffect;
    
    [Header("Audio")]
    [SerializeField] private EventReference flourSound;
    [SerializeField] private EventReference explosionSound;
    
    [Header("Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float particleDelay = 0.77f;
    [SerializeField] private float flourDurationBeforeExplosion = 0.5f; // tempo que a farinha fica visível antes de explodir
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private LayerMask wallLayer; // opcional: para otimizar detecção
    
    [Header("Lighter Reference")]
    [SerializeField] private bool isLighterActive = false; // você pode referenciar isso de outro script

    private bool isPlaying = false;
    private Coroutine currentRoutine;

    // Método público para outros scripts setarem o estado do isqueiro
    public void SetLighterActive(bool active)
    {
        isLighterActive = active;
    }

    public void OnThrowRice(InputAction.CallbackContext context)
    {
        if (context.performed && !isPlaying) 
        {
            isPlaying = true;
            isLighterActive = true;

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
            Vector3 effectPosition = directionSource.position + directionSource.forward * 1f + directionSource.up * -0.4f;

            flourEffect.transform.position = effectPosition;
            flourEffect.transform.rotation = directionSource.rotation;

            flourEffect.Clear(true);
            flourEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            flourEffect.Play();
        }

        // Se o isqueiro estiver ativo, explode após um curto período
        if (isLighterActive)
        {
            yield return new WaitForSeconds(flourDurationBeforeExplosion);
            
            // Para a farinha
            flourEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            
            // Trigger explosão
            TriggerExplosion();
            
            // Espera a duração da explosão
            if (explosionEffect != null)
            {
                yield return new WaitForSeconds(explosionEffect.main.duration);
            }
        }
        else
        {
            // Espera a duração normal da farinha
            yield return new WaitForSeconds(flourEffect.main.duration);
        }

        isPlaying = false;
        currentRoutine = null;
    }

    private void TriggerExplosion()
    {
        if (explosionEffect == null) return;

        Transform directionSource = playerCamera != null ? playerCamera.transform : transform;
        Vector3 explosionPosition = directionSource.position + directionSource.forward * 1f + directionSource.up * -0.4f;

        // Posiciona e ativa a explosão
        explosionEffect.transform.position = explosionPosition;
        explosionEffect.transform.rotation = directionSource.rotation;
        
        explosionEffect.Clear(true);
        explosionEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        explosionEffect.Play();

        // 🔊 Som da explosão
        if (!explosionSound.IsNull)
            RuntimeManager.PlayOneShot(explosionSound, explosionPosition);

        // Detecta paredes destrutíveis próximas
        DetectAndDestroyWalls(explosionPosition);
    }

    private void DetectAndDestroyWalls(Vector3 explosionPosition)
    {
        // Encontra todos os colliders na área da explosão
        Collider[] hitColliders = Physics.OverlapSphere(explosionPosition, explosionRadius, wallLayer);

        foreach (Collider hit in hitColliders)
        {
            // Verifica se tem a tag de parede destrutível
            if (hit.CompareTag("DestructibleWall"))
            {
                DestroyWall(hit.gameObject);
            }
        }
    }

    private void DestroyWall(GameObject wall)
    {
        // Você pode adicionar efeitos visuais/sonoros aqui antes de destruir
        Debug.Log($"Destruindo parede: {wall.name}");
        
        // Opcional: adicionar partículas de destruição, som, etc
        
        Destroy(wall);
    }

    // Visualização do raio de explosão no editor
    private void OnDrawGizmosSelected()
    {
        if (!isLighterActive || playerCamera == null) return;

        Gizmos.color = Color.red;
        Transform directionSource = playerCamera.transform;
        Vector3 explosionPosition = directionSource.position + directionSource.forward * 1f + directionSource.up * -0.4f;
        Gizmos.DrawWireSphere(explosionPosition, explosionRadius);
    }
}