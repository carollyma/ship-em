using System.Collections;
using UnityEngine;

public class SergioHealthPickup : MonoBehaviour
{
    [Header("Recuperação")]
    [SerializeField] private float quantidadeRecuperada = 25f;

    [Header("Animação Visual")]
    [SerializeField] private float velocidadeRotacao = 90f;
    [SerializeField] private float alturaFlutuacao = 0.15f;
    [SerializeField] private float velocidadeFlutuacao = 2.5f;

    [Header("Reaparecimento (Respawn)")]
    [SerializeField] private bool reaparecerDepois = true;
    [SerializeField] private float tempoParaReaparecer = 15f;

    private Vector3 posicaoInicial;
    private Collider colisor;
    private MeshRenderer[] renderizadores;
    private bool disponivel = true;

    private void Awake()
    {
        posicaoInicial = transform.position;
        colisor = GetComponent<Collider>();
        renderizadores = GetComponentsInChildren<MeshRenderer>();
    }

    private void Update()
    {
        if (!disponivel) return;

        // Faz o Kit Médico girar continuamente e flutuar suavemente
        transform.Rotate(Vector3.up, velocidadeRotacao * Time.deltaTime, Space.World);
        float novoY = posicaoInicial.y + Mathf.Sin(Time.time * velocidadeFlutuacao) * alturaFlutuacao;
        transform.position = new Vector3(posicaoInicial.x, novoY, posicaoInicial.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!disponivel) return;

        // Adapte a chamada abaixo para o método de cura do seu script de vida do Sergio, se tiver nome diferente
        if (other.CompareTag("Player") || other.GetComponentInParent<CharacterController>() != null || other.GetComponentInParent<Rigidbody>() != null)
        {
            // Tenta chamar RecuperarVida / Curar no jogador (SendMessage funciona sem precisar saber o nome exato da classe)
            other.SendMessageUpwards("RecuperarVida", quantidadeRecuperada, SendMessageOptions.DontRequireReceiver);
            other.SendMessageUpwards("Curar", quantidadeRecuperada, SendMessageOptions.DontRequireReceiver);
            other.SendMessageUpwards("AdicionarVida", quantidadeRecuperada, SendMessageOptions.DontRequireReceiver);

            Debug.Log($"Item de recuperação coletado! (+{quantidadeRecuperada} de vida)");

            if (reaparecerDepois)
                StartCoroutine(RotinaRespawn());
            else
                Destroy(gameObject);
        }
    }

    private IEnumerator RotinaRespawn()
    {
        disponivel = false;
        if (colisor != null) colisor.enabled = false;
        foreach (var rend in renderizadores)
            rend.enabled = false;

        yield return new WaitForSeconds(tempoParaReaparecer);

        disponivel = true;
        if (colisor != null) colisor.enabled = true;
        foreach (var rend in renderizadores)
            rend.enabled = true;
    }
}