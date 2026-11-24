using UnityEngine;

public class VelocidadeColetavel : MonoBehaviour
{
    public float velocidadeAtribuida = 22f;
    public float duracao = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Movimento player = other.GetComponent<Movimento>();

            if (player != null)
            {
                player.AtivarVelocidade(velocidadeAtribuida, duracao);

                Destroy(gameObject);
            }
        }
    }
}