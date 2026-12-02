using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.UIElements;

public class JogadorFantasma : MonoBehaviour
{
    public float velocidadeF;

    void Update()
    {
        Vector3 andarfrente = transform.position * velocidadeF;
        transform.position = Vector3.Lerp(transform.position, andarfrente, velocidadeF * Time.deltaTime);
    }
}
