using UnityEngine;
using System.Collections.Generic;

public class PontoRua : MonoBehaviour
{
    [Tooltip("Arraste aqui o próximo ponto da rua (ou os pontos de saída de um cruzamento)")]
    public List<PontoRua> proximosPontos = new List<PontoRua>();

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position + Vector3.up * 0.3f, 0.4f);

        Gizmos.color = Color.cyan;
        foreach (PontoRua proximo in proximosPontos)
        {
            if (proximo != null)
            {
                Vector3 inicio = transform.position + Vector3.up * 0.3f;
                Vector3 fim = proximo.transform.position + Vector3.up * 0.3f;
                Gizmos.DrawLine(inicio, fim);
            }
        }
    }
}