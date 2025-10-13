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
    [SerializeField] private EventReference sirenSound;
    
    [Header("Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float particleDelay = 0.77f;
    [SerializeField] private float flourDurationBeforeExplosion = 0.5f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private LayerMask wallLayer;

    [Header("Lighter Reference")]
    [SerializeField] private bool isLighterActive = false;

    [Header("Wall Replacement")]
    [Tooltip("Prefab da parede destruída que vai substituir a original")]
    [SerializeField] private GameObject destroyedWallPrefab;
    [SerializeField] private GameObject originalWallPrefab;

    private bool isPlaying = false;
    private Coroutine currentRoutine;

    public void SetLighterActive(bool active)
    {
        isLighterActive = active;
    }

    public void OnThrowRice(InputAction.CallbackContext context)
    {
        if (context.performed && !isPlaying && TakeRice.takeRice == true) 
        {
            isPlaying = true;
            //isLighterActive = true;

            if (!flourSound.IsNull)
                RuntimeManager.PlayOneShot(flourSound, transform.position);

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

        if (isLighterActive)
        {
            yield return new WaitForSeconds(flourDurationBeforeExplosion);
            
            flourEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            TriggerExplosion();

            if (explosionEffect != null)
                yield return new WaitForSeconds(explosionEffect.main.duration);
        }
        else
        {
            yield return new WaitForSeconds(flourEffect.main.duration);
        }

        isPlaying = false;
        currentRoutine = null;
    }

    private void TriggerExplosion()
    {
        if (explosionEffect == null) return;

        Transform directionSource = playerCamera != null ? playerCamera.transform : transform;
        Vector3 explosionPosition = directionSource.position + directionSource.forward * 3f + directionSource.up * -0.4f;

        explosionEffect.transform.position = explosionPosition;
        explosionEffect.transform.rotation = directionSource.rotation;

        explosionEffect.Clear(true);
        explosionEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        explosionEffect.Play();

        if (!explosionSound.IsNull)
        {
            RuntimeManager.PlayOneShot(explosionSound, explosionPosition);
            RuntimeManager.PlayOneShot(sirenSound, transform.position);
        }
            

        DetectAndReplaceWalls(explosionPosition);
    }

    private void DetectAndReplaceWalls(Vector3 explosionPosition)
    {
        Collider[] hitColliders = Physics.OverlapSphere(explosionPosition, explosionRadius, wallLayer);

        foreach (Collider hit in hitColliders)
        {
            if (hit.CompareTag("DestructibleWall"))
            {
                ReplaceWall(hit.gameObject);
            }
        }
    }

    private void ReplaceWall(GameObject wall)
    {
        if (destroyedWallPrefab == null)
        {
            Debug.LogWarning("Prefab da parede destruída não foi atribuído no Inspector!");
            return;
        }

        originalWallPrefab.SetActive(false);
        destroyedWallPrefab.SetActive(true);
    }

    private void OnDrawGizmosSelected()
    {
        if (!isLighterActive || playerCamera == null) return;

        Gizmos.color = Color.red;
        Transform directionSource = playerCamera.transform;
        Vector3 explosionPosition = directionSource.position + directionSource.forward * 1f + directionSource.up * -0.4f;
        Gizmos.DrawWireSphere(explosionPosition, explosionRadius);
    }
}
