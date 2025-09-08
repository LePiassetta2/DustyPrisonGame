using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject menuPrincipal;
    public GameObject menuOptions;
    public GameObject menuCredits;

    public void Jogar()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void AbrirOptions()
    {
         menuOptions.SetActive(true);
    }
    public void FecharOptions()
    {
         menuOptions.SetActive(false);
    }
    public void AbrirMainMenu()
    {
         menuPrincipal.SetActive(true);
    }
    public void FecharMainMenu()
    {
         menuPrincipal.SetActive(false);
    }
    public void AbrirCreditsMenu()
    {
         menuCredits.SetActive(true);
    }
    public void FecharCreditsMenu()
    {
         menuCredits.SetActive(false);
    }
}
