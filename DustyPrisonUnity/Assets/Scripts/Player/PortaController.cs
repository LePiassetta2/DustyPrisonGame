using UnityEngine;

public class PortaController : MonoBehaviour
{
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Abrir()
    {
        if (anim != null)
            anim.SetTrigger("Abrir");
    }

    public void Fechar()
    {
        if (anim != null)
            anim.SetTrigger("Fechar");
    }

    public void AbrirFecharRapido()
    {
        Abrir();
        Fechar();
    }
}