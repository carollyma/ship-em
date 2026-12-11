using System.Collections.Generic;
using UnityEngine;

public class NPC2 : MonoBehaviour
{
    [Header("Rota de Pontos")]
    public PontoCaminho[] pontos;
    public float velocidade = 2.2f;
    public float velocidadeGiro = 8f;
    public float distanciaChegada = 0.5f;

    private PontoCaminho pontoAtual;
    private PontoCaminho pontoAnterior;
    private int indiceLista = 0;
    private Animator anim;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        if (anim != null)
            anim.applyRootMotion = false;

        IniciarRota();
    }

    void IniciarRota()
    {
        // 1. Pega o primeiro ponto válido configurado no Inspector
        if (pontos != null)
        {
            for (int i = 0; i < pontos.Length; i++)
            {
                if (pontos[i] != null)
                {
                    indiceLista = i;
                    pontoAtual = pontos[i];
                    return;
                }
            }
        }

        // 2. Se nenhum ponto foi atribuído no Inspector, busca o PontoCaminho mais próximo
        PontoCaminho[] todos = FindObjectsByType<PontoCaminho>(FindObjectsSortMode.None);
        float menorDist = float.MaxValue;

        for (int i = 0; i < todos.Length; i++)
        {
            float d = Vector3.Distance(transform.position, todos[i].transform.position);
            if (d < menorDist)
            {
                menorDist = d;
                pontoAtual = todos[i];
            }
        }
    }

    void Update()
    {
        if (pontoAtual == null)
        {
            AtualizarEstado(0);
            return;
        }

        AtualizarEstado(1);

        Vector3 destino = pontoAtual.transform.position;
        Vector3 posAtualPlana = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 destinoPlano = new Vector3(destino.x, 0f, destino.z);
        Vector3 direcao = (destinoPlano - posAtualPlana).normalized;

        if (direcao != Vector3.zero)
        {
            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, velocidadeGiro * Time.deltaTime);
        }

        Vector3 novaPos = Vector3.MoveTowards(posAtualPlana, destinoPlano, velocidade * Time.deltaTime);
        transform.position = new Vector3(novaPos.x, transform.position.y, novaPos.z);

        if (Vector3.Distance(posAtualPlana, destinoPlano) <= distanciaChegada)
        {
            AvancarProximoPonto();
        }
    }

    void AvancarProximoPonto()
    {
        // Se você colocou uma lista com vários pontos no Inspector, segue a ordem da lista
        if (pontos != null && pontos.Length > 1)
        {
            indiceLista = (indiceLista + 1) % pontos.Length;
            pontoAtual = pontos[indiceLista];
            return;
        }

        // Caso contrário, segue automaticamente pelas 'Conexoes' do PontoCaminho atual
        if (pontoAtual.conexoes != null)
        {
            List<PontoCaminho> proximos = new List<PontoCaminho>();
            foreach (PontoCaminho c in pontoAtual.conexoes)
            {
                if (c != null && c != pontoAnterior)
                    proximos.Add(c);
            }

            if (proximos.Count > 0)
            {
                pontoAnterior = pontoAtual;
                pontoAtual = proximos[Random.Range(0, proximos.Count)];
                return;
            }

            // Se chegou em um ponto sem saída, permite voltar pelo ponto anterior
            if (pontoAnterior != null)
            {
                PontoCaminho temp = pontoAtual;
                pontoAtual = pontoAnterior;
                pontoAnterior = temp;
            }
        }
    }

    void AtualizarEstado(int estado)
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;

        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == "Estado" && param.type == AnimatorControllerParameterType.Int)
            {
                anim.SetInteger("Estado", estado);
                break;
            }
        }
    }
}