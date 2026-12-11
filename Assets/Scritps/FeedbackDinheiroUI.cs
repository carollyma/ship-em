using UnityEngine;
using TMPro;

public class FeedbackDinheiroUI : MonoBehaviour
{
    [Header("Configuração da Animação")]
    [SerializeField] private float velocidadeSubida = 80f;
    [SerializeField] private float duracao = 1.6f;
    [SerializeField] private TextMeshProUGUI textoValor;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private float tempoDecorrido = 0f;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Configurar(float valorGanho)
    {
        if (textoValor == null)
            textoValor = GetComponentInChildren<TextMeshProUGUI>();

        if (textoValor != null)
            textoValor.text = $"+ R$ {valorGanho:F2}";
    }

    private void Update()
    {
        tempoDecorrido += Time.deltaTime;

        // 1. Faz o ícone + valor subirem na tela
        if (rectTransform != null)
            rectTransform.anchoredPosition += Vector2.up * velocidadeSubida * Time.deltaTime;

        // 2. Faz desaparecer suavemente na metade final da animação
        float progresso = tempoDecorrido / duracao;
        if (canvasGroup != null)
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, Mathf.Max(0f, (progresso - 0.4f) / 0.6f));

        // 3. Destrói o objeto quando terminar
        if (tempoDecorrido >= duracao)
            Destroy(gameObject);
    }
}