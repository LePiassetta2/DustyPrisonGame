using UnityEngine;

public class ToiletInteraction : MonoBehaviour
{
    [SerializeField] private GameObject fixedToilet;
    [SerializeField] private GameObject brokenToilet;
    [SerializeField] private TimerController timerController;

    private bool quebrado = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Toilet") && !quebrado)
        {
            fixedToilet.SetActive(false);
            brokenToilet.SetActive(true);

            quebrado = true;
            timerController.IniciarTimer();
        }
    }

    public void ConsertarToilet()
    {
        fixedToilet.SetActive(true);
        brokenToilet.SetActive(false);
        quebrado = false;
    }
}