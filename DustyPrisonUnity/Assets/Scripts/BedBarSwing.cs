using UnityEngine;
using UnityEngine.InputSystem;

public class BedBarSwing : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string triggerName = "Click";

    private PlayerInput playerInput;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    // ✅ Esse método é o que faltava — o Inventory vai chamá-lo
    public void SetAnimatorReference(Animator animatorRef)
    {
        animator = animatorRef;
    }

    public void RegisterInputEvents()
    {
        playerInput = FindObjectOfType<PlayerInput>();

        if (playerInput != null)
        {
            // Conecta uma única função a todos os inputs
            playerInput.onActionTriggered += OnActionTriggered;
            Debug.Log("Eventos conectados via onActionTriggered para " + gameObject.name);
        }
        else
        {
            Debug.LogError("PlayerInput não encontrado na cena!");
        }
    }

    private void OnDestroy()
    {
        if (playerInput != null)
            playerInput.onActionTriggered -= OnActionTriggered;
    }

    // Chamado sempre que QUALQUER ação é executada
    private void OnActionTriggered(InputAction.CallbackContext context)
    {
        // Filtra pelo nome da Action configurada no Input Actions
        if (context.action.name == "Attack" && context.performed)
        {
            if (!Inventory.isHandingBar) return;

            if (animator == null)
                animator = GetComponent<Animator>();

            if (animator != null)
            {
                Debug.Log("Ataque executado via PlayerInput.onActionTriggered!");
                animator.SetTrigger(triggerName);
            }
            else
            {
                Debug.LogWarning("Animator não encontrado!");
            }
            print ("ta certo");
        }
    }
}
