using UnityEngine;
using System.Collections.Generic;

public class CarroNPC : MonoBehaviour
{
    [Header("Rota da Rua")]
    [Tooltip("Opcional: se deixar vazio, o carro busca automaticamente o ponto à frente ao iniciar")]
    public PontoRua pontoAtual;
    public float distanciaChegada = 1.5f;

    [Header("Velocidade e Direção")]
    public float velocidadeMaxima = 8f;
    public float aceleracao = 5f;
    public float frenagem = 14f;
    public float velocidadeGiro = 4f;

    [Header("Sensores (Fila de Carros e Chão)")]
    public float distanciaSensorFrente = 6f;
    public float alturaSensor = 0.8f;
    public LayerMask camadaObstaculos = ~0;
    public LayerMask camadaChao = ~0;

    [Header("Rodas (Opcional)")]
    public Transform[] rodas;
    public float velocidadeGiroRoda = 360f;

    private float velocidadeAtual = 0f;
    private ZonaParadaCarro zonaParadaAtual;

    void Start()
    {
        if (pontoAtual == null)
            pontoAtual = EncontrarPontoInicial();
    }

    void Update()
    {
        bool pararNoFarol = zonaParadaAtual != null
                            && !zonaParadaAtual.PodePassar()
                            && zonaParadaAtual.MesmaDirecao(transform);

        bool pararPorObstaculo = TemObstaculoNaFrente();

        bool deveParar = pararNoFarol || pararPorObstaculo || pontoAtual == null;
        float velocidadeAlvo = deveParar ? 0f : velocidadeMaxima;
        float taxa = deveParar ? frenagem : aceleracao;

        velocidadeAtual = Mathf.MoveTowards(velocidadeAtual, velocidadeAlvo, taxa * Time.deltaTime);

        if (pontoAtual != null)
        {
            SeguirPonto();
        }

        transform.position += transform.forward * velocidadeAtual * Time.deltaTime;

        GirarRodas();
        ManterNoChao();
    }

    void SeguirPonto()
    {
        Vector3 direcao = pontoAtual.transform.position - transform.position;
        direcao.y = 0f;

        if (direcao.magnitude <= distanciaChegada)
        {
            AvancarProximoPonto();
            return;
        }

        if (velocidadeAtual > 0.1f && direcao.sqrMagnitude > 0.01f)
        {
            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, velocidadeGiro * Time.deltaTime);
        }
    }

    void AvancarProximoPonto()
    {
        if (pontoAtual.proximosPontos == null || pontoAtual.proximosPontos.Count == 0)
        {
            pontoAtual = null;
            return;
        }

        List<PontoRua> validos = new List<PontoRua>();
        foreach (PontoRua p in pontoAtual.proximosPontos)
        {
            if (p != null)
                validos.Add(p);
        }

        if (validos.Count > 0)
            pontoAtual = validos[Random.Range(0, validos.Count)];
        else
            pontoAtual = null;
    }

    bool TemObstaculoNaFrente()
    {
        Vector3 origem = transform.position + Vector3.up * alturaSensor;
        Vector3 metadeCaixa = new Vector3(0.9f, 0.5f, 0.2f);

        RaycastHit[] hits = Physics.BoxCastAll(
            origem,
            metadeCaixa,
            transform.forward,
            transform.rotation,
            distanciaSensorFrente,
            camadaObstaculos,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform != transform && !hit.transform.IsChildOf(transform))
                return true;
        }

        return false;
    }

    void ManterNoChao()
    {
        Vector3 origemChao = transform.position + Vector3.up * 1.5f;
        RaycastHit[] hits = Physics.RaycastAll(origemChao, Vector3.down, 5f, camadaChao, QueryTriggerInteraction.Ignore);

        float maiorAltura = float.MinValue;
        bool achou = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;

            if (hit.point.y > maiorAltura)
            {
                maiorAltura = hit.point.y;
                achou = true;
            }
        }

        if (achou)
        {
            Vector3 pos = transform.position;
            pos.y = maiorAltura;
            transform.position = pos;
        }
    }

    void GirarRodas()
    {
        if (rodas == null || rodas.Length == 0 || velocidadeAtual <= 0.05f)
            return;

        float angulo = (velocidadeAtual / Mathf.Max(0.1f, velocidadeMaxima)) * velocidadeGiroRoda * Time.deltaTime;
        foreach (Transform roda in rodas)
        {
            if (roda != null)
                roda.Rotate(Vector3.right, angulo, Space.Self);
        }
    }

    PontoRua EncontrarPontoInicial()
    {
        PontoRua[] todos = FindObjectsByType<PontoRua>(FindObjectsSortMode.None);
        PontoRua melhorFrente = null;
        float menorDistFrente = float.MaxValue;
        PontoRua maisProximoGeral = null;
        float menorDistGeral = float.MaxValue;

        foreach (PontoRua p in todos)
        {
            Vector3 dir = p.transform.position - transform.position;
            dir.y = 0f;
            float dist = dir.magnitude;

            if (dist < menorDistGeral)
            {
                menorDistGeral = dist;
                maisProximoGeral = p;
            }

            if (Vector3.Dot(transform.forward, dir.normalized) > 0.3f && dist < menorDistFrente)
            {
                menorDistFrente = dist;
                melhorFrente = p;
            }
        }

        return melhorFrente != null ? melhorFrente : maisProximoGeral;
    }

    void OnTriggerEnter(Collider other)
    {
        ZonaParadaCarro zona = other.GetComponent<ZonaParadaCarro>();
        if (zona != null)
            zonaParadaAtual = zona;
    }

    void OnTriggerExit(Collider other)
    {
        ZonaParadaCarro zona = other.GetComponent<ZonaParadaCarro>();
        if (zona != null && zona == zonaParadaAtual)
            zonaParadaAtual = null;
    }
}