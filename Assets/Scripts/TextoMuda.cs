using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TextoMuda : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TMP_Text Texto;

    public Color corInicial = Color.gray;
    public Color corFinal = Color.white;
   public void OnPointerEnter(PointerEventData eventData)
    {
        Texto.color = corFinal;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        Texto.color = corInicial;
    }
}
