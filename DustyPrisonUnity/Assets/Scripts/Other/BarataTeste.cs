using UnityEngine;

public class BarataTeste : MonoBehaviour
{
    public float velocidade = 3f;      // Velocidade da barata
    public float raio = 5f;            // Raio máximo para se mover
    public float tempoMudanca = 1.5f;  // Tempo entre mudanças de direção

    private Vector3 pontoInicial;
    private Vector3 destino;
    private float contadorTempo;

    void Start()
    {
        pontoInicial = transform.position;
        EscolherNovoDestino();
        contadorTempo = 0f;
    }

    void Update()
    {
        // Move a barata para o destino
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);

        contadorTempo += Time.deltaTime;

        // Se chegou no destino ou passou tempo para mudar, escolhe outro ponto aleatório
        if (Vector3.Distance(transform.position, destino) < 0.1f || contadorTempo >= tempoMudanca)
        {
            EscolherNovoDestino();
            contadorTempo = 0f;
        }
    }

    void EscolherNovoDestino()
    {
        // Escolhe ponto aleatório dentro do raio
        float x = Random.Range(-raio, raio);
        float z = Random.Range(-raio, raio);
        destino = pontoInicial + new Vector3(x, 0, z);
    }
}