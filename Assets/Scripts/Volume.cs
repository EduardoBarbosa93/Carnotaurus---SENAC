using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class Volume : MonoBehaviour
{
    public TMP_Text textovalor;
    public AudioMixer audiomixer;

    public string parametroVolume;

    public int volume = 10;
    public int volumemax = 15;
    public int volumemin = 0;

    void Start()
    {
        AtualizarVolume();
    }

    public void Aumentar()
    {
        volume++;

        if (volume > volumemax)
        {
            volume = volumemax;
        }
        AtualizarVolume();
    }
    public void Diminuir ()
    {
        volume--;

        if (volume < volumemin)
        {
            volume = volumemin;
        }
        AtualizarVolume();
    }

    void AtualizarVolume ()
    {
        textovalor.text = volume.ToString();

        float decibeis = volume == 0
    ? -80f
    : Mathf.Lerp(-40f, 0f, volume / 20f);

        audiomixer.SetFloat(parametroVolume, decibeis);
    }

}
