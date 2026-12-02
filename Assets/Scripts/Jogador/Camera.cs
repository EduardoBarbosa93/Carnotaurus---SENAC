using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform jogador;

    public Vector3 deslocamento = new Vector3(0f, 5f, -10f);

    public float suavizacao = 5f;

    private void LateUpdate()
    {
        Vector3 PosicaoDesejada =
            jogador.TransformPoint(deslocamento);

        transform.position = Vector3.Lerp(transform.position,PosicaoDesejada,suavizacao * Time.deltaTime);

        Quaternion RotacaoDesejada = Quaternion.LookRotation(jogador.position - transform.position,jogador.up );

        transform.rotation = Quaternion.Slerp(transform.rotation,RotacaoDesejada,suavizacao * Time.deltaTime);
    }
}