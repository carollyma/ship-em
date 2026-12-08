using UnityEngine;
using System.Collections.Generic;

public class PontoCaminho : MonoBehaviour
{
    [Tooltip("Arraste para cá os próximos pontos conectados a este (esquinas ou o outro lado da faixa)")]
    public List<PontoCaminho> conexoes = new List<PontoCaminho>();

    [HideInInspector]
    public List<PontoCaminho> vizinhos = new List<PontoCaminho>();

    void Awake()
    {
        // Garante ligação automática nos dois sentidos (ida e volta)
        foreach (PontoCaminho p in conexoes)
        {
            if (p != null && !vizinhos.Contains(p))
                vizinhos.Add(p);

            if (p != null && !p.vizinhos.Contains(this))
                p.vizinhos.Add(this);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position + Vector3.up * 0.2f, 0.3f);

        Gizmos.color = Color.green;
        foreach (PontoCaminho p in conexoes)
        {
            if (p != null)
            {
                Gizmos.DrawLine(transform.position + Vector3.up * 0.2f, p.transform.position + Vector3.up * 0.2f);
            }
        }
    }
}