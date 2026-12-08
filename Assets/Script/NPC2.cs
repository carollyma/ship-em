using UnityEngine;
using System.Collections.Generic;

public class NPC2 : MonoBehaviour
{
    [Header("Rota nas Calçadas")]
    [Tooltip("Opcional: se deixar vazio, o NPC busca o ponto mais próximo ao iniciar")]
    public PontoCaminho pontoAtual;
    public float distanciaChegada = 0.6f;

    [Header("Movimento e Pausa")]
    public float velocidade = 2.2f;
    public float velocidadeGiro = 6f;
    public float tempoAndando = 5f;
    public float tempoParado = 2f;

    [Header("Detecção de Paredes e Chão")]
    public float distanciaObstaculo = 1.0f;
    public float alturaSensor = 1f;
    public LayerMask camadaObstaculos = ~0;
    public LayerMask camadaChao = ~0;

    private float cronometro;
    private bool estaParado = false;
    private Quaternion rotacaoAlvo;
    private Animator anim;
    private int estadoAtual = -1;

    private PontoCaminho pontoAnterior;
    private ZonaTravessia zonaAtual;
    private bool esperandoFarol = false;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();

        if (pontoAtual == null)
            pontoAtual = EncontrarPontoMaisProximo();

        if (pontoAtual == null)
            EscolherNovaDirecaoAleatoria();
    }

    void Update()
    {
        // 1. Espera na calçada se o farol estiver verde ou amarelo
        if (zonaAtual != null)
        {
            if (!zonaAtual.PodeAtravessar() && (esperandoFarol || zonaAtual.EstaIndoParaRua(transform)))
            {
                esperandoFarol = true;
                AtualizarEstadoAnimacao(0);
                ManterNoChao();
                return;
            }
            else
            {
                esperandoFarol = false;
            }
        }
        else
        {
            esperandoFarol = false;
        }

        // 2. Pausa ocasional na esquina
        if (estaParado)
        {
            cronometro += Time.deltaTime;
            AtualizarEstadoAnimacao(0);

            if (cronometro >= tempoParado)
            {
                estaParado = false;
                cronometro = 0f;
                if (pontoAtual == null)
                    EscolherNovaDirecaoAleatoria();
            }

            ManterNoChao();
            return;
        }

        // 3. Movimento seguindo os pontos da calçada
        if (pontoAtual != null)
        {
            SeguirPontosCalçada();
        }
        else
        {
            AndarAleatoriamente();
        }

        ManterNoChao();
    }

    void SeguirPontosCalçada()
    {
        // Se outro NPC ou objeto bloquear a calçada na frente, aguarda um instante
        if (TemObstaculoNaFrente())
        {
            AtualizarEstadoAnimacao(0);
            return;
        }

        AtualizarEstadoAnimacao(1);

        Vector3 direcao = pontoAtual.transform.position - transform.position;
        direcao.y = 0f;

        if (direcao.magnitude <= distanciaChegada)
        {
            AvancarParaProximoPonto();
            return;
        }

        rotacaoAlvo = Quaternion.LookRotation(direcao.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, velocidadeGiro * Time.deltaTime);
        transform.position += transform.forward * velocidade * Time.deltaTime;
    }

    void AvancarParaProximoPonto()
    {
        if (pontoAtual.vizinhos == null || pontoAtual.vizinhos.Count == 0)
        {
            pontoAtual = null;
            EscolherNovaDirecaoAleatoria();
            return;
        }

        // Evita voltar imediatamente para o ponto de onde veio, a menos que seja beco sem saída
        List<PontoCaminho> opcoes = new List<PontoCaminho>();
        foreach (PontoCaminho vizinho in pontoAtual.vizinhos)
        {
            if (vizinho != null && vizinho != pontoAnterior)
                opcoes.Add(vizinho);
        }

        if (opcoes.Count == 0)
            opcoes.AddRange(pontoAtual.vizinhos);

        PontoCaminho proximo = opcoes[Random.Range(0, opcoes.Count)];
        pontoAnterior = pontoAtual;
        pontoAtual = proximo;

        // 20% de chance de fazer uma breve pausa ao chegar numa esquina
        if (tempoParado > 0f && Random.value < 0.2f)
        {
            estaParado = true;
            cronometro = 0f;
        }
    }

    void AndarAleatoriamente()
    {
        cronometro += Time.deltaTime;
        AtualizarEstadoAnimacao(1);

        if (TemObstaculoNaFrente())
        {
            float giroDesvio = Random.Range(110f, 250f);
            rotacaoAlvo = Quaternion.Euler(0f, transform.eulerAngles.y + giroDesvio, 0f);
            cronometro = 0f;
        }
        else if (cronometro >= tempoAndando)
        {
            if (tempoParado > 0f)
            {
                estaParado = true;
                cronometro = 0f;
            }
            else
            {
                EscolherNovaDirecaoAleatoria();
                cronometro = 0f;
            }
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, velocidadeGiro * Time.deltaTime);
        transform.position += transform.forward * velocidade * Time.deltaTime;
    }

    PontoCaminho EncontrarPontoMaisProximo()
    {
        PontoCaminho[] todos = FindObjectsByType<PontoCaminho>(FindObjectsSortMode.None);
        PontoCaminho maisProximo = null;
        float menorDist = float.MaxValue;

        foreach (PontoCaminho p in todos)
        {
            float d = Vector3.Distance(transform.position, p.transform.position);
            if (d < menorDist)
            {
                menorDist = d;
                maisProximo = p;
            }
        }

        return maisProximo;
    }

    void OnTriggerEnter(Collider other)
    {
        ZonaTravessia zona = other.GetComponent<ZonaTravessia>();
        if (zona != null)
            zonaAtual = zona;
    }

    void OnTriggerExit(Collider other)
    {
        ZonaTravessia zona = other.GetComponent<ZonaTravessia>();
        if (zona != null && zona == zonaAtual)
        {
            zonaAtual = null;
            esperandoFarol = false;
        }
    }

    bool TemObstaculoNaFrente()
    {
        Vector3 origemSensor = transform.position + Vector3.up * alturaSensor;
        RaycastHit[] hits = Physics.RaycastAll(origemSensor, transform.forward, distanciaObstaculo, camadaObstaculos, QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform != transform && !hit.transform.IsChildOf(transform))
                return true;
        }

        return false;
    }

    void ManterNoChao()
    {
        Vector3 origemChao = transform.position + Vector3.up * 1.2f;
        RaycastHit[] hits = Physics.RaycastAll(origemChao, Vector3.down, 5f, camadaChao, QueryTriggerInteraction.Ignore);

        float maiorAlturaChao = float.MinValue;
        bool achouChao = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;

            if (hit.point.y > maiorAlturaChao)
            {
                maiorAlturaChao = hit.point.y;
                achouChao = true;
            }
        }

        if (achouChao)
        {
            Vector3 pos = transform.position;
            pos.y = maiorAlturaChao;
            transform.position = pos;
        }
    }

    void EscolherNovaDirecaoAleatoria()
    {
        rotacaoAlvo = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
    }

    void AtualizarEstadoAnimacao(int novoEstado)
    {
        if (anim == null || anim.runtimeAnimatorController == null || estadoAtual == novoEstado)
            return;

        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == "Estado" && param.type == AnimatorControllerParameterType.Int)
            {
                estadoAtual = novoEstado;
                anim.SetInteger("Estado", novoEstado);
                break;
            }
        }
    }
}