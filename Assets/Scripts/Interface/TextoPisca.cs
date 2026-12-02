using System.Collections;
using TMPro;
using UnityEngine;

public class TextoPisca : MonoBehaviour
{
  
   TextMeshProUGUI texto;
    void Start()
    {
        StartCoroutine(PiscarTexto());
        texto = GetComponent<TextMeshProUGUI>();
    }

    IEnumerator PiscarTexto()
    {
        while (true)
        {
            Color cor = texto.color;
            cor.a = 0;
            texto.color = cor;

            yield return new WaitForSeconds(0.5f);

            cor.a = 1;
            texto.color = cor;

            yield return new WaitForSeconds(0.5f);
        }
    }
}
