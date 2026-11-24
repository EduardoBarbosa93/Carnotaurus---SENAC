using UnityEngine;

public class Perseguição : MonoBehaviour
{
    public Transform jogador;
    public float velocidade = 5f;
    public float distanciaJogador = 1f;

    void Update()
    {
        if (jogador == null)
            return;

        float distancia = Vector3.Distance(transform.position, jogador.position);

        if (distancia > distanciaJogador)
        {
            transform.position = Vector3.MoveTowards(transform.position, jogador.position, velocidade * Time.deltaTime);
        }
    }

}
