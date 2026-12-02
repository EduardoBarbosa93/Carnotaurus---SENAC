using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Jogador : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidadeConstante = 20f;
    public float velocidadeLado = 5f;

    [Header("Deslizar")]
    private float alturaoriginal;
    private Vector3 CentroOriginal;
    public bool EstaDeslizando = false;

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
    [SerializeField] private CharacterController playerCollider;
    public bool pausado = false;
    public AudioSource musica;
    public GameObject MenuPause;
    public GameObject TelaMorte;
    private Morte morte;
    

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        morte = FindAnyObjectByType<Morte>();
        Debug.Log(morte);

        velocidadeOriginal = velocidadeConstante;
        alturaoriginal = playerCollider.height;
        CentroOriginal = playerCollider.center;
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
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                Deslizada();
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

        if (morte.gameover)
        {
            GameOver();
        }
        else
        {
            TelaMorte.SetActive(false);
        }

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

    public void GameOver()
    {
        Debug.Log("Game overrrrr");
        Time.timeScale = 0f;
        TelaMorte.SetActive(true);
    }

    void Deslizada()
    {

        playerCollider.height = alturaoriginal - 0.4f;
        playerCollider.center = new Vector3(CentroOriginal.x,CentroOriginal.y - 0.2f, CentroOriginal.z );

        if (EstaDeslizando)
        {
            return;
        }
        EstaDeslizando = true;
        animator.SetTrigger("Deslizada");

        Invoke(nameof(FimDeslizada), 1f);
    }

    void FimDeslizada()
    {
        EstaDeslizando = false;
        playerCollider.height = alturaoriginal;
        playerCollider.center = CentroOriginal;
    }

}