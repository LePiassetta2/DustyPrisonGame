using UnityEngine;

public class CreditsScroll : MonoBehaviour
{
    [Header("Configurações de movimento")]
    public float velocidade = 30f;       // Velocidade de subida (em unidades por segundo)
    public float limiteY = 800f;         // Altura máxima antes de reiniciar
    public float posicaoInicialY = -500f; // Posição inicial (de onde o texto reaparece por baixo)

    private Vector3 pos;

    void Start()
    {
        pos = transform.localPosition;
        pos.y = posicaoInicialY;
        transform.localPosition = pos;
    }

    void Update()
    {
        // Move o objeto pra cima
        pos = transform.localPosition;
        pos.y += velocidade * Time.deltaTime;
        transform.localPosition = pos;

        // Quando passa do limite, volta pra baixo
        if (pos.y >= limiteY)
        {
            pos.y = posicaoInicialY;
            transform.localPosition = pos;
        }
    }
}