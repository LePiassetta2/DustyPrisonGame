using UnityEngine;
using FMODUnity;

public class PortaController : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private EventReference portaSound;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Abrir()
    {
        if (anim != null)
        {
            anim.SetTrigger("Abrir");
            
        }
            
    }

    public void Fechar()
    {
        if (anim != null)
        {
            anim.SetTrigger("Fechar");
            
        }
            
    }

    public void AbrirFecharRapido()
    {
        Abrir();
        AudioPorta();
        Fechar();
        AudioPorta();
        
    }
    public void AudioPorta()
    {
        RuntimeManager.PlayOneShot(portaSound, transform.position);
    }
}