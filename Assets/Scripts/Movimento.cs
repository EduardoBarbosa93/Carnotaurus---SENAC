using Unity.VisualScripting;
using UnityEngine;

public class Movimento : MonoBehaviour
{
    [Header("movimento")]
    public float velocidadeConstante = 5f;
    public float velocidadeLado = 5f;
    public float deslizamento = 0.1f;
    public CharacterController controller;

    [Header("Pulo")]
    public float forcaPulo = 5f;
    public float gravidade = -9.81f;
    private float velocidadeY;

    [Header("Deslizamento")]

    public float Alturay = 0.5f;
    [Header("Tempo")]
    private float velocidadeOriginal;
    private float tempoRestante;
    private bool efeitoAtivo = false;


    private void Start()
    {
        controller = GetComponent<CharacterController>();
        velocidadeOriginal = velocidadeConstante;
    }
    public void AtivarVelocidade(float novaVelocidade, float duracao)
    {
        velocidadeConstante = novaVelocidade;
        tempoRestante = duracao;
        efeitoAtivo = true;
    }


    private void Update()
    {
        if (efeitoAtivo)
        {
            tempoRestante -= Time.deltaTime;
            if (tempoRestante <= 0)
            {
               velocidadeConstante  = velocidadeOriginal;
                efeitoAtivo = false;
            }
        }
        float frente = velocidadeConstante;
        float lado = Input.GetAxis("Horizontal") * velocidadeLado;

        if (controller.isGrounded)
        {
            if (velocidadeY < 0)
            {
                velocidadeY = -2f;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                velocidadeY = forcaPulo;
            }
        }

        velocidadeY += gravidade * Time.deltaTime;

        Vector3 movimento = transform.right * lado + transform.forward * frente + transform.up * velocidadeY;

        controller.Move(movimento * Time.deltaTime);
    }
}