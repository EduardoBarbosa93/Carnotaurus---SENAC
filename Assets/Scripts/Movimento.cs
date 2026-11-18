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

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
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

        Vector3 movimento = new Vector3(lado,velocidadeY,frente);

        controller.Move(movimento * Time.deltaTime);
    }
}