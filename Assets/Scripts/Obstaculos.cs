using System;
using UnityEngine;

public class Obstaculos : MonoBehaviour
{
   public bool tocoujogador = false;
    Perseguição vidaj;

    private void Start()
    {
        vidaj = FindAnyObjectByType<Perseguição>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            Jogador jogador = other.GetComponent<Jogador>();
           
            if (jogador != null)
            {
                Debug.Log("Colidiu com o jogador");
                Destroy(gameObject);
                jogador.machucar();
                vidaj.jogadorvida--;

            }
        }
    }
}
