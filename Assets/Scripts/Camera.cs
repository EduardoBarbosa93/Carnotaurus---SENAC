using UnityEngine;
using UnityEngine.Rendering;

public class PlayerCamera : MonoBehaviour
{
    
        public Transform jogador; 

        public Vector3 deslocamento = new Vector3(0f, 5f, -10f);

        public float suavizacao = 5f; 

        private void LateUpdate()
        {
            Vector3 PosicaoDesejada = jogador.position + deslocamento;
            transform.position = Vector3.Lerp(transform.position, PosicaoDesejada, suavizacao * Time.deltaTime);
            transform.LookAt(jogador); 
        }
    
}
