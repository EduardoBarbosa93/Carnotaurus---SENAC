using UnityEngine;
using System.Collections;
public class ObstaculosParedes : MonoBehaviour
{
    public bool tocoujogador = false;
    public float TempoSemColisao = 5f;

    private Collider parede;
    private bool ativada = false;

    private void Start()
    {
        parede = GetComponent<Collider>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!ativada)
        {
            StartCoroutine(DesativarParede());
        }
    }

    private IEnumerator DesativarParede()
    {
        ativada = true;

        parede.enabled = false;

        yield return new WaitForSeconds(TempoSemColisao);

        parede.enabled = true;

        ativada = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Jogador jogador = other.GetComponent<Jogador>();

            if (jogador != null)
            {
                Debug.Log("Colidiu com o jogador");

                jogador.machucar();
            }
        }
    }
}
