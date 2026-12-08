using UnityEngine;
using UnityEngine.EventSystems;

public class PontoAmareloUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private EntregaAtiva dadosEntrega;

    public void Configurar(EntregaAtiva dados)
    {
        dadosEntrega = dados;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (dadosEntrega != null)
        {
            GerenciadorEntregas1.Instance.MostrarTooltip(dadosEntrega, eventData.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        GerenciadorEntregas1.Instance.EsconderTooltip();
    }
}