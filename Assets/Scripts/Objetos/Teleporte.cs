using JetBrains.Annotations;
using UnityEngine;
public class Teleporte : MonoBehaviour
{
    public Transform destinojogador;
    
    public Transform Inimigo;


    private void OnTriggerEnter(Collider other)
    {

        CharacterController jogador = other.GetComponentInParent<CharacterController>();

        if (jogador != null && jogador.CompareTag("Player"))
        {
            jogador.enabled = false;


            jogador.transform.position = destinojogador.position;
            jogador.transform.rotation = destinojogador.rotation;
            Debug.Log("Destino: " + destinojogador.eulerAngles);
            Debug.Log("Jogador: " + jogador.transform.eulerAngles);
            Inimigo.transform.rotation = destinojogador.rotation;
       

            jogador.enabled = true;


        }
    }
}
