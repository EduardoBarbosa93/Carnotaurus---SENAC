using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [Header("Jogar")]
    [SerializeField] private Vector3 coordenadaInicial;
    [SerializeField] private GameObject jogador;

    [Header("Opções")]
    [SerializeField] public GameObject painelOpcoes;
    [SerializeField] public GameObject PainelMenuInicial;
    
    [Header("Musica")]
    [SerializeField] private AudioSource musicaMenu;
    [SerializeField] private AudioSource musicaGameplay;

    [Header("Botões")]

    private Button Iniciar;
    private Button Opcoes;
    private Button SairOpcoes;
    private Button Sair;
 

    private void Start()
    {

        AudioListener.volume = 0.5f;
    }
    public void Jogar()

    {
        SceneManager.LoadScene("polo");
        jogador.transform.position = coordenadaInicial;
        jogador.SetActive(false);
        musicaMenu.Stop();
        musicaGameplay.Play();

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
