using JetBrains.Annotations;
using UnityEngine;

public class Teleporte : MonoBehaviour
{
    public Transform destino;
    public Vector3 PosicaoDoJogador = new Vector3(90, 0, 0);

    private void OnTriggerEnter(Collider other)
    {

        CharacterController jogador = other.GetComponentInParent<CharacterController>();

        if (jogador != null &&
            jogador.CompareTag("Player"))
        {
            jogador.enabled = false;

            jogador.transform.position = destino.position;
            jogador.transform.rotation = Quaternion.Euler(PosicaoDoJogador);

            jogador.enabled = true;

        }
    }
}