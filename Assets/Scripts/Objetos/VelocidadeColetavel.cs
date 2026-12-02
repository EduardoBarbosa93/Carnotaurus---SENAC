using UnityEngine;

public class VelocidadeColetavel : MonoBehaviour
{
    public float velocidadeAtribuida = 22f;
    public float duracao = 5f;
    public bool coletado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Jogador player = other.GetComponent<Jogador>();
            coletado = true;

            if (player != null)
            {
                player.AtivarVelocidade(velocidadeAtribuida, duracao);

                Destroy(gameObject);
            }
        }
    }
}