using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuManager : MonoBehaviour
{    
     [Header("Menus")]
     public GameObject menuPrincipal;
     public GameObject menuOptions;
     public GameObject menuCredits;

     public void Jogar()
     {
          SceneManager.LoadScene("SampleScene");
     }
     public void Sair()
     {
          Debug.Log("jogo fechado");
        
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false; // Para o Play Mode no editor
        #else
            Application.Quit(); // Fecha o jogo no build
        #endif
     }
     public void AbrirMenu(GameObject menu)
     {
          if (menu != null)
          menu.SetActive(true);
     }

     public void FecharMenu(GameObject menu)
     {
          if (menu != null)
          menu.SetActive(false);
     }
}
