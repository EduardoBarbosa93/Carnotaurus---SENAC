using UnityEngine;

public class Perseguição : MonoBehaviour
{
    public Transform jogador;
    public float velocidade = 20f;
    public float distanciaJogador = 20f;
    public int jogadorvida = 3;
    VelocidadeColetavel coletado;
    private Morte morte;

    private void Start()
    {
        morte = FindAnyObjectByType<Morte>();
    }

    void LateUpdate()
    {
        if (jogador == null)
            return;
        Vector3 jogadorpos = jogador.position - jogador.forward * distanciaJogador;
        jogadorpos.y = 0;
        transform.position = Vector3.Lerp(transform.position, jogadorpos, velocidade * Time.deltaTime);
    }

    private void Update()
    {
        if(jogadorvida == 2)
        {
            distanciaJogador = 15f;
            Debug.Log("Vida do jogador: " + jogadorvida);
        }
        if (jogadorvida == 1)
        {
            distanciaJogador = 10f;
            Debug.Log("Vida do jogador: " + jogadorvida);
        }
        if (jogadorvida <= 0)
        {
            distanciaJogador = 8f;
            Debug.Log("Vida do jogador: " + jogadorvida);
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            morte.gameover = true;
        }
    }
}
