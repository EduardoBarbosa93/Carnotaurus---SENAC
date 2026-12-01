using System.Collections;
using TMPro;
using UnityEngine;

public class TextoPisca : MonoBehaviour
{
  
   public TMP_Text texto;
    void Start()
    {
        StartCoroutine(PiscarTexto());
    }

    IEnumerator PiscarTexto()
    {
        while (true)
        {
            texto.enabled = !texto.enabled;
            yield return new WaitForSeconds(0.5f);
        }
    }
}
