using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class UIManager : MonoBehaviour
{
    public static List<string> haveCellPhone = new List<string>();
    public static UIManager instance;
    private Look lookScript;
    public GameObject greenDot;
    public GameObject whiteDot;
    [SerializeField] private GameObject pickButton;
    [SerializeField] private GameObject dropButton;
    [SerializeField] private GameObject equipButton;
    [SerializeField] private GameObject cellButton;

    [Header("Menus")]
     public GameObject menuPrincipal;
     public GameObject menuOptions;
     public GameObject menuCredits;
    
 

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        //
    }

    void Update()
    {
        
    }

    public void SetGreenDot(bool state)
    {
        greenDot.SetActive(state);
    }
    
    public void ShowPickButton()
    {
        if (pickButton != null) pickButton.SetActive(true);
        if (dropButton != null) dropButton.SetActive(false);
    }

    public void ShowDropButton()
    {
        if (pickButton != null) pickButton.SetActive(false);
        if (dropButton != null) dropButton.SetActive(true);
    }
    public void ShowEquipButton(bool state)
    {
        if (equipButton != null) equipButton.SetActive(state);
    }

    public void ShowCellButton()
    {
        if (cellButton != null) cellButton.SetActive(true);
    }
     public void TrocarCena(string nomeCena)
     {
          SceneManager.LoadScene(nomeCena);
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

    public void OnMenuEvent(InputAction.CallbackContext context)
    {
        bool isActive = menuOptions.activeSelf; // checa se está ativo
        menuOptions.SetActive(!isActive);   

        if (lookScript != null)
    {
        // desativa o Look se o menu está ativo agora, ativa se o menu estiver fechado
        lookScript.enabled = !menuOptions.activeSelf;
    }

    }
    

}
