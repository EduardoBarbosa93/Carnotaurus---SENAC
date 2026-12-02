using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [Header("Jogar")]
    [SerializeField] private Vector3 coordenadaInicial;
    [SerializeField] private GameObject jogador;
    [SerializeField] public bool jogar = false;

    [Header("Opções")]
    [SerializeField] public GameObject painelOpcoes;
    [SerializeField] public GameObject PainelMenuInicial;
    
    [Header("Musica")]
    [SerializeField] private AudioSource musicaMenu;

    [Header("Botões")]

    private Button Iniciar;
    private Button Opcoes;
    private Button SairOpcoes;
    private Button Sair;

    private Coletavel_Pontos pontos;

    private void Start()
    {
        pontos = FindAnyObjectByType<Coletavel_Pontos>();
        AudioListener.volume = 0.5f;
    }
    public void Jogar()

    {
        SceneManager.LoadScene("polo");
        Time.timeScale = 1f;
        jogador.transform.position = coordenadaInicial;
        jogador.SetActive(false);
        musicaMenu.Stop();
        jogar = true;

    }
    public void AbrirOpcoes()
    {
        painelOpcoes.SetActive(true);

    }

    public void AlterarVolume(float volume)

    {

        AudioListener.volume = volume;
        if (AudioListener.volume == 0f)
        {

            Debug.Log("Volume desligado");

        }

        else
        {

            Debug.Log("Volume alterado para: " + volume);

        }
    }


    public void FecharOpcoes()
    {
        painelOpcoes.SetActive(false);

    }


    public void SairJogo()
    {
        Debug.Log("Sair do jogo");
        Application.Quit();

    }

}
