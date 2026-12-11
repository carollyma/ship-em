using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct PerfilVisualVeiculoUI
{
    public TipoVeiculo tipoVeiculo;
    public Vector2 posicaoImagemVeiculo;
    public float escalaImagemVeiculo;
    public Vector2 posicaoGrid;
    public float tamanhoCelulaPx;
}

public class InventarioUIController : MonoBehaviour
{
    public static InventarioUIController Instancia { get; private set; }

    [Header("Modo de Teste Isolado")]
    [Tooltip("Quando marcado, bloqueia a abertura do inventário 2D de veículos para testar apenas caixas 3D e carrinho.")]
    public bool desabilitarInventarioParaTestes = true;

    [Header("Painéis e Visual do Veículo")]
    public GameObject painelPopUp;
    public RectTransform rectPanelPopUp;
    public RectTransform areaEsperaRect;
    public Image imagemFundoVeiculoTopView;
    public RectTransform containerGrid;
    public RectTransform containerItens;

    [Header("Prefabs e Escalas")]
    public GameObject prefabSlotQuad;
    public ItemUI2D prefabItemUI;
    public float tamanhoCelulaAreaEspera = 42f;

    [Header("Configuração Visual por Veículo")]
    public List<PerfilVisualVeiculoUI> perfisVisuais = new List<PerfilVisualVeiculoUI>();

    [Header("Ponto de Descarte 3D")]
    public Transform pontoDescarregarNoChao;

    [HideInInspector] public List<ItemArmazenado2D> itensEmEspera = new List<ItemArmazenado2D>();

    private InventarioVeiculo2D inventarioAtual;
    private List<GameObject> slotsGerados = new List<GameObject>();
    private List<ItemUI2D> itensUIGerados = new List<ItemUI2D>();

    public bool EstaAberto => !desabilitarInventarioParaTestes && painelPopUp != null && painelPopUp.activeSelf;

    private void Awake()
    {
        Instancia = this;
        if (painelPopUp != null) painelPopUp.SetActive(false);
    }

    public void AbrirInventario(InventarioVeiculo2D inventario, Transform pontoSaida3D)
    {
        if (desabilitarInventarioParaTestes)
            return;

        inventarioAtual = inventario;
        if (pontoSaida3D != null) pontoDescarregarNoChao = pontoSaida3D;

        if (painelPopUp != null) painelPopUp.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void FecharInventario()
    {
        if (painelPopUp != null) painelPopUp.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        inventarioAtual = null;
    }

    public void ConstruirVisualGrid()
    {
        if (desabilitarInventarioParaTestes) return;
    }

    public void RedesenharTodosOsItens()
    {
        if (desabilitarInventarioParaTestes) return;
    }

    public void DescarregarItemParaMundo(ItemArmazenado2D item)
    {
        if (desabilitarInventarioParaTestes || inventarioAtual == null || pontoDescarregarNoChao == null) return;
        inventarioAtual.RemoverUmaUnidadeParaMundo(item, pontoDescarregarNoChao.position, Quaternion.identity);
    }
}