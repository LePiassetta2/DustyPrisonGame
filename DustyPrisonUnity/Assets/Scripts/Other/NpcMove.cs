using UnityEngine;
using UnityEngine.AI;

public class NpcMove : MonoBehaviour
{
    public Transform alvo; // arraste o objeto no Inspector
    private NavMeshAgent agente;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        
    }

    public void IdaEncanador()
    {
        if (alvo != null)
        {
            agente.SetDestination(alvo.position);
        }
    }
}
