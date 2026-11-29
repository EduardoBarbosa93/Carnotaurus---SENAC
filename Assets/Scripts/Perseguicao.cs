using UnityEngine;

public class Perseguição : MonoBehaviour
{
    public Transform jogador;
    public float velocidade = 20f;
    public float distanciaJogador = 10f;
    VelocidadeColetavel coletado;

    void LateUpdate()
    {
        if (jogador == null)
            return;
        Vector3 jogadorpos = jogador.position - jogador.forward * distanciaJogador;
        transform.position = Vector3.Lerp(transform.position, jogadorpos, velocidade * Time.deltaTime);
    }

}
