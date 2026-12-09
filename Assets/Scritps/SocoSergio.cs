using System.Collections.Generic;
using UnityEngine;

public class SocoSergio : MonoBehaviour
{
    public int danoDoSoco = 25;
    public Animator animatorSergio; // Arraste o SergioConcluido aqui no Inspector

    [Header("Assistência de Mira")]
    [Tooltip("Ajuda a alinhar o soco com um inimigo bem na frente do Sérgio.")]
    public bool usarAssistenciaLeve = true;
    public float alcanceAssistencia = 2.2f;
    [Range(0f, 1f)] public float precisaoMinimaDot = 0.65f; // ~50 graus à frente

    private HashSet<VidaPolicial> alvosAcertadosNesteSoco = new HashSet<VidaPolicial>();
    private bool estavaAtacando = false;

    private void Update()
    {
        if (animatorSergio == null) return;

        bool atacandoAgora = animatorSergio.GetCurrentAnimatorStateInfo(0).IsName("Attack");

        // No instante em que o soco começa, limpa a lista de atingidos e aplica assistência leve
        if (atacandoAgora && !estavaAtacando)
        {
            alvosAcertadosNesteSoco.Clear();
            if (usarAssistenciaLeve)
                AlinharComInimigoNaFrente();
        }

        estavaAtacando = atacandoAgora;
    }

    private void AlinharComInimigoNaFrente()
    {
        Transform raizSergio = animatorSergio.transform;
        Collider[] proximos = Physics.OverlapSphere(raizSergio.position, alcanceAssistencia);

        VidaPolicial melhorAlvo = null;
        float melhorDot = precisaoMinimaDot;

        foreach (var col in proximos)
        {
            VidaPolicial policial = col.GetComponentInParent<VidaPolicial>();
            if (policial == null) continue;

            Vector3 dirParaAlvo = policial.transform.position - raizSergio.position;
            dirParaAlvo.y = 0f;
            if (dirParaAlvo.sqrMagnitude < 0.001f) continue;
            dirParaAlvo.Normalize();

            float dot = Vector3.Dot(raizSergio.forward, dirParaAlvo);
            if (dot > melhorDot)
            {
                melhorDot = dot;
                melhorAlvo = policial;
            }
        }

        if (melhorAlvo != null)
        {
            Vector3 dirFinal = melhorAlvo.transform.position - raizSergio.position;
            dirFinal.y = 0f;
            if (dirFinal.sqrMagnitude > 0.001f)
                raizSergio.rotation = Quaternion.LookRotation(dirFinal.normalized, Vector3.up);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (animatorSergio != null && animatorSergio.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            VidaPolicial policial = other.GetComponent<VidaPolicial>();
            if (policial == null)
                policial = other.GetComponentInParent<VidaPolicial>();

            // Evita aplicar dano duplicado no mesmo golpe
            if (policial != null && !alvosAcertadosNesteSoco.Contains(policial))
            {
                alvosAcertadosNesteSoco.Add(policial);
                policial.TomarDano(danoDoSoco);
            }
        }
    }
}