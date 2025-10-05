using UnityEngine;
using UnityEngine.InputSystem;

public class BedBarSwing : MonoBehaviour
{
    [Header("Animação")]
    [SerializeField] private Animator animator;
    [SerializeField] private string triggerName = "Click";

    private InputAction attackAction;
    public bool attackPressed = false;

    public static bool brakeToilet = false;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        // Cria a InputAction "Attack" que dispara com o botão esquerdo do mouse
        attackAction = new InputAction("Attack", binding: "<Mouse>/leftButton");

        // Registra o evento
        attackAction.performed += OnAttack;

        // Ativa a ação
        attackAction.Enable();

    }

    private void OnDestroy()
    {
        // Limpeza
        attackAction.performed -= OnAttack;
        attackAction.Disable();
    }

    void Update()
    {
        if(attackPressed == true && PlayerInteraction.isToiletViewing == true)
        {
            brakeToilet = true;
           if(brakeToilet == true)
           {
            //print("ab");
           }
        }
        else
        {
            attackPressed = false;
            brakeToilet = false;
        }
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        attackPressed = true;

        // Confirma que o personagem está com a barra equipada
        if (!Inventory.isHandingBar)
            return;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.SetTrigger(triggerName);
        }
        else
        {
            Debug.LogWarning("Animator não encontrado!");
        }
    
    }

    // Opcional: mudar o Animator dinamicamente
    public void SetAnimatorReference(Animator animatorRef)
    {
        animator = animatorRef;
    }
}

