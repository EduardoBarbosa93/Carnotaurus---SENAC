using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Jogador : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidadeConstante = 20f;
    public float velocidadeLado = 5f;

    [Header("Pulo")]
    public float forcaPulo = 5f;
    public float gravidade = -9.81f;
    private float velocidadeY;

    [Header("Efeitos")]
    private float velocidadeOriginal;
    private float tempoRestante;
    private bool efeitoAtivo = false;

    [Header("Componentes")]
    public CharacterController controller;
    private Animator animator;
    public bool pausado = false;
    public AudioSource musica;
    public GameObject MenuPause;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        velocidadeOriginal = velocidadeConstante;
    }


    public void AtivarVelocidade(float novaVelocidade, float duracao)
    {
        velocidadeConstante = novaVelocidade;
        tempoRestante = duracao;
        efeitoAtivo = true;
    }
    
    public void machucar()
    {
        animator.SetTrigger("Obstaculo");
        AtivarVelocidade(2f, 3f);
    }
    private void Update()
    {
        if (efeitoAtivo)
        {
            tempoRestante -= Time.deltaTime;

            if (tempoRestante <= 0)
            {
                velocidadeConstante = velocidadeOriginal;
                efeitoAtivo = false;
            }
        }

        float frente = velocidadeConstante;
        float lado = Input.GetAxis("Horizontal") * velocidadeLado;

        // Pulo
        if (controller.isGrounded)
        {
            if (velocidadeY < 0)
            {
                velocidadeY = -2f;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                velocidadeY = forcaPulo;
                animator.SetTrigger("Pulo");
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausado)
            {
                Continuar();
            }
            else
            {
                Pausar();
            }
        }

        
        velocidadeY += gravidade * Time.deltaTime;

        Vector3 movimento =
            transform.right * lado +
            transform.forward * frente +
            transform.up * velocidadeY;

        controller.Move(movimento * Time.deltaTime);
    }

    public void Continuar()
    {
        Time.timeScale = 1f;
        pausado = false;
        musica.UnPause();
        MenuPause.SetActive(false);
    }

    public void Pausar()
    {
        Time.timeScale = 0f;
        pausado = true;
        musica.Pause();
        MenuPause.SetActive(true);
    }

}