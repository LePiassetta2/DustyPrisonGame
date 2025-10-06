using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif
using FMODUnity;
using FMOD.Studio;

public class UIManager : MonoBehaviour
{
    public static List<string> haveCellPhone = new List<string>();
    public static UIManager instance;
    public Look lookScript;
    public GameObject greenDot;
    public GameObject whiteDot;
    [SerializeField] private GameObject pickButton;
    [SerializeField] private GameObject dropButton;
    [SerializeField] private GameObject equipButton;
    [SerializeField] private GameObject cellButton;
    [SerializeField] private GameObject riceButton;
    [SerializeField] private GameObject posterButton;

    [SerializeField] private GameObject barButton;
    [SerializeField] private GameObject lighetButton;
    [SerializeField] private EventReference Music;
    [SerializeField] private EventReference MusicFinal;

    private EventInstance musicInstance; // 🔹 Referência da música

    [Header("Menus")]
    public GameObject menuPrincipal;
    public GameObject menuOptions;
    public GameObject menuCredits;

    [Header("Imagens de Transição")]
    [SerializeField] private GameObject imagem1;
    [SerializeField] private GameObject imagem2;
    [SerializeField] private GameObject imagem3;
    [SerializeField] private GameObject imagem4;
    [SerializeField] private GameObject imagem5;
    [SerializeField] private GameObject imagem6;

    private void Awake()
    {
        instance = this;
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

    public void ShowEquipButton(bool state) 
    { 
        if (equipButton != null) equipButton.SetActive(state); 
    }

    public void ShowCellButton() 
    { 
        if (cellButton != null) cellButton.SetActive(true); 
    }

    public void ShowDropButton() 
    { 
        if (pickButton != null) pickButton.SetActive(false); 
        if (dropButton != null) dropButton.SetActive(true); 
    }
    public void ShowRiceButton()
    {
        riceButton.SetActive(true);
    }
    public void ShowPosterButton()
    {
        posterButton.SetActive(true);
    }
    public void ShowLighterButton()
    {
        lighetButton.SetActive(true);
    }
    public void ShowBarButton()
    {
        barButton.SetActive(true);
    }


    public void CenaMenu(string nomeCena)
    {
        SceneManager.LoadScene(nomeCena);
    }

    public void TrocarCena(string nomeCena)
    {
        StartCoroutine(TransicaoCena(nomeCena));
    }

    public void CutsceneFinal()
    {
        StartCoroutine(Final());
    }


    private IEnumerator TransicaoCena(string nomeCena)
    {
        // Garante que todas começam desativadas
        if (imagem1 != null) imagem1.SetActive(false);
        if (imagem2 != null) imagem2.SetActive(false);
        if (imagem3 != null) imagem3.SetActive(false);

        // 🔹 Criar e tocar a música antes das imagens
        musicInstance = RuntimeManager.CreateInstance(Music);
        musicInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
        musicInstance.start();

        // 1ª imagem
        if (imagem1 != null) imagem1.SetActive(true);
        yield return new WaitForSeconds(4f);
        if (imagem1 != null) imagem1.SetActive(false);

        // 2ª imagem
        if (imagem2 != null) imagem2.SetActive(true);
        yield return new WaitForSeconds(4f);
        if (imagem2 != null) imagem2.SetActive(false);

        // 3ª imagem
        if (imagem3 != null) imagem3.SetActive(true);
        yield return new WaitForSeconds(4f);
        if (imagem3 != null) imagem3.SetActive(false);

        // 🔹 Parar a música antes da troca da cena
        musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicInstance.release();

        // Troca de cena no final
        SceneManager.LoadScene(nomeCena);
    }

    private IEnumerator Final()
    {
        // Garante que todas começam desativadas
        if (imagem4 != null) imagem4.SetActive(false);
        if (imagem5 != null) imagem5.SetActive(false);
        if (imagem6 != null) imagem6.SetActive(false);

        // 🔹 Criar e tocar a música antes das imagens
        musicInstance = RuntimeManager.CreateInstance(MusicFinal);
        musicInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
        musicInstance.start();

        // 1ª imagem
        if (imagem4 != null) imagem4.SetActive(true);
        yield return new WaitForSeconds(4f);
        if (imagem4 != null) imagem4.SetActive(false);

        // 2ª imagem
        if (imagem5 != null) imagem5.SetActive(true);
        yield return new WaitForSeconds(4f);
        if (imagem5 != null) imagem5.SetActive(false);

        // 3ª imagem
        if (imagem6 != null) imagem6.SetActive(true);
        yield return new WaitForSeconds(4f);
        if (imagem6 != null) imagem6.SetActive(false);

        // 🔹 Parar a música antes da troca da cena
        musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicInstance.release();

        // Troca de cena no final
        SceneManager.LoadScene("StartMenu");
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
        if (!context.performed) return;

        bool isActive = menuOptions.activeSelf; // checa se está ativo
        menuOptions.SetActive(!isActive);

        // desativa o Look se o menu está ativo agora, ativa se o menu estiver fechado
        lookScript.enabled = !menuOptions.activeSelf;

        if (menuOptions.activeSelf)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

    }
}
