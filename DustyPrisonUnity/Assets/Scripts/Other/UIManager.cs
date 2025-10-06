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

    [Header("Músicas")]
    [SerializeField] private EventReference Music;
    [SerializeField] private EventReference MusicFinal;
    [SerializeField] private EventReference StartMenuMusic; // 🔹 Música do menu inicial

    private EventInstance musicInstance; // 🔹 Referência da música atual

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

    private void Start()
    {
        // 🔹 Verifica a cena atual e toca a música do menu, se for o caso
        string cenaAtual = SceneManager.GetActiveScene().name;

        if (cenaAtual == "StartMenu" && StartMenuMusic.IsNull == false)
        {
            musicInstance = RuntimeManager.CreateInstance(StartMenuMusic);
            musicInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
            musicInstance.start();
        }
    }

    private void OnDestroy()
    {
        // 🔹 Garante que a música atual pare ao destruir o objeto
        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            musicInstance.release();
        }
    }

    // ------------------------------------------------------------------------
    // BOTÕES DE INTERAÇÃO
    // ------------------------------------------------------------------------

    public void SetGreenDot(bool state) => greenDot.SetActive(state);
    public void ShowPickButton()
    {
        pickButton?.SetActive(true);
        dropButton?.SetActive(false);
    }
    public void ShowEquipButton(bool state) => equipButton?.SetActive(state);
    public void ShowCellButton() => cellButton?.SetActive(true);
    public void ShowDropButton()
    {
        pickButton?.SetActive(false);
        dropButton?.SetActive(true);
    }
    public void ShowRiceButton() => riceButton?.SetActive(true);
    public void ShowPosterButton() => posterButton?.SetActive(true);
    public void ShowLighterButton() => lighetButton?.SetActive(true);
    public void ShowBarButton() => barButton?.SetActive(true);

    // ------------------------------------------------------------------------
    // TROCA DE CENAS E CUTSCENES
    // ------------------------------------------------------------------------

    public void CenaMenu(string nomeCena)
    {
        SceneManager.LoadScene(nomeCena);
    }

    public void TrocarCena(string nomeCena)
    {
        // 🔹 Para música atual (com fade suave)
        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            musicInstance.release();
        }

        StartCoroutine(TransicaoCena(nomeCena));
    }

    public void CutsceneFinal()
    {
        // 🔹 Para música atual (com fade suave)
        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            musicInstance.release();
        }

        StartCoroutine(Final());
    }

    private IEnumerator TransicaoCena(string nomeCena)
    {
        // 🔹 Garante que não haja som tocando antes de iniciar a transição
        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            musicInstance.release();
        }

        // Garante que todas começam desativadas
        imagem1?.SetActive(false);
        imagem2?.SetActive(false);
        imagem3?.SetActive(false);

        // 🔹 Criar e tocar a música antes das imagens
        musicInstance = RuntimeManager.CreateInstance(Music);
        musicInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
        musicInstance.start();

        // 1ª imagem
        imagem1?.SetActive(true);
        yield return new WaitForSeconds(4f);
        imagem1?.SetActive(false);

        // 2ª imagem
        imagem2?.SetActive(true);
        yield return new WaitForSeconds(4f);
        imagem2?.SetActive(false);

        // 3ª imagem
        imagem3?.SetActive(true);
        yield return new WaitForSeconds(4f);
        imagem3?.SetActive(false);

        // 🔹 Parar a música antes da troca da cena
        musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicInstance.release();

        // Troca de cena no final
        SceneManager.LoadScene(nomeCena);
    }

    private IEnumerator Final()
    {
        // 🔹 Garante que não haja som tocando antes de iniciar a cutscene final
        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            musicInstance.release();
        }

        // Garante que todas começam desativadas
        imagem4?.SetActive(false);
        imagem5?.SetActive(false);
        imagem6?.SetActive(false);

        // 🔹 Criar e tocar a música antes das imagens
        musicInstance = RuntimeManager.CreateInstance(MusicFinal);
        musicInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
        musicInstance.start();

        // 1ª imagem
        imagem4?.SetActive(true);
        yield return new WaitForSeconds(4f);
        imagem4?.SetActive(false);

        // 2ª imagem
        imagem5?.SetActive(true);
        yield return new WaitForSeconds(4f);
        imagem5?.SetActive(false);

        // 3ª imagem
        imagem6?.SetActive(true);
        yield return new WaitForSeconds(4f);
        imagem6?.SetActive(false);

        // 🔹 Parar a música antes da troca da cena
        musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicInstance.release();

        // Troca de cena no final
        SceneManager.LoadScene("StartMenu");
    }

    // ------------------------------------------------------------------------
    // MENU PRINCIPAL
    // ------------------------------------------------------------------------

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

        bool isActive = menuOptions.activeSelf;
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
