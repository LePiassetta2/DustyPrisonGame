using UnityEngine;
using FMODUnity;

public class ToiletInteraction : MonoBehaviour
{
    [SerializeField] private GameObject fixedToilet;
    [SerializeField] private GameObject brokenToilet;
    [SerializeField] private TimerController timerController;

    [Header("Som do vaso quebrando (FMOD)")]
    [SerializeField] private EventReference toiletBreakSound;

    private bool quebrado = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Toilet") && !quebrado)
        {
            fixedToilet.SetActive(false);
            brokenToilet.SetActive(true);

            quebrado = true;
            timerController.IniciarTimer();

            // Toca o som configurado no FMOD
            if (!toiletBreakSound.IsNull)
            {
                RuntimeManager.PlayOneShot(toiletBreakSound, transform.position);
            }
        }
    }

    public void ConsertarToilet()
    {
        fixedToilet.SetActive(true);
        brokenToilet.SetActive(false);
        quebrado = false;
    }
}
