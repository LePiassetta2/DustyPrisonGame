using System.Collections;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light targetLight;          // Luz que vai tremer
    public float minIntensity = 0.8f;  // Intensidade mínima
    public float maxIntensity = 1.2f;  // Intensidade máxima
    public float flickerSpeed = 0.05f; // Velocidade do tremor

    public float offIntervalMin = 5f;  // Intervalo mínimo para desligar
    public float offIntervalMax = 15f; // Intervalo máximo para desligar
    public float offDuration = 1f;     // Tempo que a luz fica desligada

    private float initialIntensity;

    void Start()
    {
        if (targetLight == null)
            targetLight = GetComponent<Light>();

        initialIntensity = targetLight.intensity;

        // Começa o loop de desligar e ligar
        StartCoroutine(ToggleLightRoutine());
    }

    void Update()
    {
        // Flicker leve de intensidade
        if (targetLight.enabled)
        {
            float newIntensity = Random.Range(minIntensity, maxIntensity) * initialIntensity;
            targetLight.intensity = Mathf.Lerp(targetLight.intensity, newIntensity, flickerSpeed);
        }
    }

    IEnumerator ToggleLightRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(offIntervalMin, offIntervalMax);
            yield return new WaitForSeconds(waitTime);

            // Desliga a luz
            targetLight.enabled = false;
            yield return new WaitForSeconds(offDuration);

            // Liga a luz de novo
            targetLight.enabled = true;
        }
    }
}
