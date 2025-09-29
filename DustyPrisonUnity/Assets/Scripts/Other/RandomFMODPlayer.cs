using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using System.Collections;

public class RandomFMODPlayer : MonoBehaviour
{
    [Header("Eventos FMOD")]
    public EventReference event1;
    public EventReference event2;
    public EventReference event3;
    public EventReference event4;

    [Header("Tempo Aleatório (segundos)")]
    public float minTime = 2f;
    public float maxTime = 5f;

    private void Start()
    {
        StartCoroutine(PlayRandomSoundLoop());
    }

    private IEnumerator PlayRandomSoundLoop()
    {
        while (true)
        {
            // Espera um tempo aleatório
            float waitTime = Random.Range(minTime, maxTime);
            yield return new WaitForSeconds(waitTime);

            // Escolhe um evento aleatório
            EventReference chosenEvent = GetRandomEvent();

            if (chosenEvent.IsNull) continue; // segurança

            // Toca o evento
            RuntimeManager.PlayOneShot(chosenEvent, transform.position);
        }
    }

    private EventReference GetRandomEvent()
    {
        int randomIndex = Random.Range(0, 4);
        switch (randomIndex)
        {
            case 0: return event1;
            case 1: return event2;
            case 2: return event3;
            case 3: return event4;
            default: return event1;
        }
    }
}
