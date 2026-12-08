using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class GerenciadorEntregas1 : MonoBehaviour
{
    public static GerenciadorEntregas1 Instance { get; private set; }

    [Header("Configuração do Mapa e Presets")]
    [SerializeField] private List<PontoFixoMapa> pontosFixos;
    [SerializeField] private List<PresetEntregasSO> presetsDisponiveis;
    [SerializeField] private GameObject prefabPontoAmarelo;
    [SerializeField] private Transform containerPontosMapa;

    [Header("UI do Celular")]
    [SerializeField] private Transform containerListaCelular;
    [SerializeField] private GameObject prefabItemCelular;

    [Header("UI do Tooltip (Hover no Mapa)")]
    [SerializeField] private GameObject painelTooltip;
    [SerializeField] private TextMeshProUGUI textoTooltip;

    private List<EntregaAtiva> entregasDaRun = new List<EntregaAtiva>();
    private bool runEmAndamento = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        EsconderTooltip();
    }

    // Chame este método passando o número do preset sorteado (ex: 1, 2 ou 3)
    public void IniciarRun(int numeroPreset)
    {
        if (runEmAndamento)
        {
            Debug.LogWarning("Finalize todas as entregas da run atual antes de sortear novamente.");
            return;
        }

        PresetEntregasSO preset = presetsDisponiveis.FirstOrDefault(p => p.numeroPreset == numeroPreset);
        if (preset == null)
        {
            Debug.LogError($"Preset {numeroPreset} não encontrado!");
            return;
        }

        if (preset.itensDoPreset.Count > pontosFixos.Count)
        {
            Debug.LogError("Existem mais itens no preset do que pontos fixos no mapa!");
            return;
        }

        LimparUI();
        entregasDaRun.Clear();

        // 1. Copia e embaralha os itens e os pontos para garantir zero repetição
        List<string> itensEmbaralhados = Embaralhar(new List<string>(preset.itensDoPreset));
        List<PontoFixoMapa> pontosEmbaralhados = Embaralhar(new List<PontoFixoMapa>(pontosFixos));

        // 2. Pareia cada item único a um ponto fixo único
        for (int i = 0; i < itensEmbaralhados.Count; i++)
        {
            PontoFixoMapa pontoEscolhido = pontosEmbaralhados[i];
            string itemEscolhido = itensEmbaralhados[i];

            EntregaAtiva novaEntrega = new EntregaAtiva
            {
                ponto = pontoEscolhido,
                item = itemEscolhido,
                entregue = false
            };

            // Instancia o ponto amarelo diretamente dentro do PosMapa correspondente e zera a posição local
            GameObject marcador = Instantiate(prefabPontoAmarelo, pontoEscolhido.posicaoNoMapaUI);
            marcador.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            // Configura o script de hover do ponto amarelo
            marcador.GetComponent<PontoAmareloUI>().Configurar(novaEntrega);
            novaEntrega.marcadorInstanciado = marcador;

            entregasDaRun.Add(novaEntrega);
        }

        runEmAndamento = true;
        AtualizarCelular();
    }

    public void ConcluirEntrega(string idPonto)
    {
        EntregaAtiva entrega = entregasDaRun.FirstOrDefault(e => e.ponto.idPonto == idPonto && !e.entregue);
        if (entrega == null) return;

        entrega.entregue = true;

        if (entrega.marcadorInstanciado != null)
            Destroy(entrega.marcadorInstanciado);

        EsconderTooltip();
        AtualizarCelular();

        // Verifica se ainda restam entregas na run
        if (!entregasDaRun.Any(e => !e.entregue))
        {
            FinalizarRun();
        }
    }

    private void FinalizarRun()
    {
        runEmAndamento = false;
        entregasDaRun.Clear();
        Debug.Log("Run concluída! Novos presets liberados.");
    }

    private void AtualizarCelular()
    {
        foreach (Transform child in containerListaCelular)
            Destroy(child.gameObject);

        foreach (var entrega in entregasDaRun.Where(e => !e.entregue))
        {
            GameObject itemUI = Instantiate(prefabItemCelular, containerListaCelular);
            TextMeshProUGUI texto = itemUI.GetComponentInChildren<TextMeshProUGUI>();

            // Celular mostra apenas rua e nome do cliente
            texto.text = $"<b>{entrega.ponto.nomeCliente}</b>\n{entrega.ponto.nomeRua}";
        }
    }

    // Chamado pelo PontoAmareloUI ao passar o mouse
    public void MostrarTooltip(EntregaAtiva dados, Vector2 posicaoTela)
    {
        painelTooltip.SetActive(true);
        painelTooltip.transform.position = posicaoTela + new Vector2(15f, -15f); // Pequeno deslocamento do cursor

        // Tooltip mostra os dados completos (Cliente, Rua e Item)
        textoTooltip.text = $"<b>Cliente:</b> {dados.ponto.nomeCliente}\n" +
                            $"<b>Rua:</b> {dados.ponto.nomeRua}\n" +
                            $"<b>Item:</b> {dados.item}";
    }

    public void EsconderTooltip()
    {
        painelTooltip.SetActive(false);
    }

    private void LimparUI()
    {
        // Limpa apenas os marcadores instanciados dentro de cada PosMapa, preservando PosMapa_1 a 4
        if (pontosFixos != null)
        {
            foreach (var ponto in pontosFixos)
            {
                if (ponto.posicaoNoMapaUI != null)
                {
                    foreach (Transform child in ponto.posicaoNoMapaUI)
                        Destroy(child.gameObject);
                }
            }
        }

        foreach (Transform child in containerListaCelular) Destroy(child.gameObject);
    }

    // Algoritmo Fisher-Yates para embaralhar sem repetir elementos
    private List<T> Embaralhar<T>(List<T> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
        return lista;
    }
}
