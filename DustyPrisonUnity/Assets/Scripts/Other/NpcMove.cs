using UnityEngine;
using UnityEngine.AI;

public class NpcMove : MonoBehaviour
{
    public Transform alvo; // alvo inicial
    public Transform voltarAlvo; // novo alvo após conserto
    public GameObject porta; // porta que vai abrir novamente
    private NavMeshAgent agente;

    private void Start()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    // movimenta o encanador até o alvo atual
    public void IdaEncanador()
    {
        if (alvo != null)
        {
            agente.SetDestination(alvo.position);
            print("meu destino é concertar a privada");
        }
    }

    // chamado quando o vaso é consertado
    public void VoltaEncanador()
    {
        agente.SetDestination(voltarAlvo.position);
        print("meu destino é o meu lugar original");
    
    }

}