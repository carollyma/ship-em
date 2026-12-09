using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarroMovement : MonoBehaviour
{
    [Header("Movimento do Carro")]
    public float velocidade = 10f;
    public float velocidadeRotacao = 6f;
    public float gravidade = -20f;
    public float velocidadeMaximaQueda = -30f;

    [Header("Detecção de Chão")]
    public LayerMask mascaraChao = ~0;
    public float offsetAlturaChao = 0f;
    public float distanciaRaycastChao = 10f;

    [Header("Rota (Loop)")]
    public Transform[] pontosRota;
    public float distanciaTrocaPonto = 2f;
    public Vector3 direcaoPadrao = Vector3.forward;

    [Header("Atropelamento")]
    public Transform raizDoCarro;
    public float velocidadeMinimaAtropelamento = 2f;
    public float danoAtropelamento = 25f;
    public float forcaEmpurrao = 14f;
    public float impulsoVerticalEmpurrao = 2f;
    public float cooldownAtropelamento = 0.6f;

    [Header("Som do Carro por Distância")]
    public Transform alvoPersonagem;
    public AudioSource audioSourceCarro;
    public AudioClip somCarroChegando;
    [Range(0f, 1f)] public float volumeMaximo = 1f;
    public float distanciaVolumeMaximo = 3f;
    public float distanciaParaTocarSom = 18f;

    private Rigidbody rb;
    private float velocidadeVertical;
    private float velocidadeRealAtual;
    private int indicePontoAtual;
    private float proximoAtropelamento;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        if (raizDoCarro == null)
            raizDoCarro = transform;

        if (audioSourceCarro == null)
            audioSourceCarro = GetComponent<AudioSource>();

        if (alvoPersonagem == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                alvoPersonagem = player.transform;
        }

        ConfigurarAudio();
    }

    private void ConfigurarAudio()
    {
        if (audioSourceCarro == null || somCarroChegando == null)
            return;

        audioSourceCarro.spatialBlend = 0f;
        audioSourceCarro.clip = somCarroChegando;
        audioSourceCarro.loop = true;
        audioSourceCarro.volume = 0f;

        if (!audioSourceCarro.isPlaying)
            audioSourceCarro.Play();
    }

    void Update()
    {
        AtualizarVolumePorDistancia();
    }

    void FixedUpdate()
    {
        AndarSozinho();
    }

    private void AtualizarVolumePorDistancia()
    {
        if (alvoPersonagem == null || audioSourceCarro == null || somCarroChegando == null)
            return;

        if (!audioSourceCarro.isPlaying)
            audioSourceCarro.Play();

        float distancia = Vector3.Distance(transform.position, alvoPersonagem.position);

        float fatorProximidade = Mathf.InverseLerp(
            distanciaParaTocarSom,
            distanciaVolumeMaximo,
            distancia
        );

        audioSourceCarro.volume = fatorProximidade * volumeMaximo;
    }

    public void AndarSozinho()
    {
        Vector3 direcaoMovimento = ObterDirecaoAlvo();
        Vector3 movimentoHorizontal = Vector3.zero;
        Quaternion rotacaoFinal = rb.rotation;

        if (direcaoMovimento.sqrMagnitude >= 0.0001f)
        {
            direcaoMovimento.Normalize();

            float anguloAlvoY = Mathf.Atan2(direcaoMovimento.x, direcaoMovimento.z) * Mathf.Rad2Deg;
            Quaternion rotacaoAlvo = Quaternion.Euler(0f, anguloAlvoY, 0f);

            rotacaoFinal = Quaternion.Slerp(
                rb.rotation,
                rotacaoAlvo,
                velocidadeRotacao * Time.fixedDeltaTime
            );

            movimentoHorizontal = direcaoMovimento * velocidade;
        }

        Vector3 posicaoAtual = rb.position;
        Vector3 proximaPosicao = posicaoAtual + movimentoHorizontal * Time.fixedDeltaTime;

        Vector3 origemRay = new Vector3(proximaPosicao.x, posicaoAtual.y + 1.5f, proximaPosicao.z);

        if (Physics.Raycast(origemRay, Vector3.down, out RaycastHit hit, distanciaRaycastChao, mascaraChao, QueryTriggerInteraction.Ignore))
        {
            float alturaAlvoY = hit.point.y + offsetAlturaChao;
            float diferencaY = alturaAlvoY - posicaoAtual.y;

            if (diferencaY <= 0.6f && velocidadeVertical <= 0.5f)
            {
                proximaPosicao.y = alturaAlvoY;
                velocidadeVertical = 0f;
            }
            else
            {
                velocidadeVertical += gravidade * Time.fixedDeltaTime;
                velocidadeVertical = Mathf.Max(velocidadeVertical, velocidadeMaximaQueda);
                proximaPosicao.y += velocidadeVertical * Time.fixedDeltaTime;

                if (proximaPosicao.y < alturaAlvoY)
                {
                    proximaPosicao.y = alturaAlvoY;
                    velocidadeVertical = 0f;
                }
            }
        }
        else
        {
            velocidadeVertical += gravidade * Time.fixedDeltaTime;
            velocidadeVertical = Mathf.Max(velocidadeVertical, velocidadeMaximaQueda);
            proximaPosicao.y += velocidadeVertical * Time.fixedDeltaTime;
        }

        rb.MoveRotation(rotacaoFinal);
        rb.MovePosition(proximaPosicao);

        Vector3 deslocamentoReal = proximaPosicao - posicaoAtual;
        deslocamentoReal.y = 0f;
        velocidadeRealAtual = Time.fixedDeltaTime > 0f ? deslocamentoReal.magnitude / Time.fixedDeltaTime : 0f;
    }

    private Vector3 ObterDirecaoAlvo()
    {
        if (pontosRota != null && pontosRota.Length > 0)
        {
            Transform alvo = EncontrarProximoPontoValido();
            if (alvo == null)
                return Vector3.zero;

            Vector3 deslocamento = alvo.position - rb.position;
            deslocamento.y = 0f;

            if (deslocamento.magnitude <= distanciaTrocaPonto)
            {
                indicePontoAtual = (indicePontoAtual + 1) % pontosRota.Length;
                alvo = EncontrarProximoPontoValido();
                if (alvo == null)
                    return Vector3.zero;

                deslocamento = alvo.position - rb.position;
                deslocamento.y = 0f;
            }

            return deslocamento;
        }

        Vector3 direcaoSemY = new Vector3(direcaoPadrao.x, 0f, direcaoPadrao.z);
        return direcaoSemY.sqrMagnitude > 0.0001f ? direcaoSemY : transform.forward;
    }

    private Transform EncontrarProximoPontoValido()
    {
        if (pontosRota == null || pontosRota.Length == 0)
            return null;

        for (int i = 0; i < pontosRota.Length; i++)
        {
            int indiceChecado = (indicePontoAtual + i) % pontosRota.Length;
            if (pontosRota[indiceChecado] != null)
            {
                indicePontoAtual = indiceChecado;
                return pontosRota[indiceChecado];
            }
        }

        return null;
    }

    private void OnTriggerEnter(Collider other)
    {
        AtropelarSeForSergio(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        AtropelarSeForSergio(collision.collider);
    }

    private void AtropelarSeForSergio(Collider other)
    {
        if (velocidadeRealAtual < velocidadeMinimaAtropelamento)
            return;

        if (Time.time < proximoAtropelamento)
            return;

        SergioHealth sergioHealth = other.GetComponentInParent<SergioHealth>();
        if (sergioHealth == null || !sergioHealth.EstaVivo)
            return;

        proximoAtropelamento = Time.time + cooldownAtropelamento;

        Vector3 direcao = other.transform.position - raizDoCarro.position;
        direcao.y = 0f;

        if (direcao.sqrMagnitude < 0.001f)
            direcao = raizDoCarro.forward;
        else
            direcao.Normalize();

        Vector3 impulso = direcao * forcaEmpurrao + Vector3.up * impulsoVerticalEmpurrao;

        /*sergioHealth.ReceberAtropelamento(danoAtropelamento, impulso);*/
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, distanciaVolumeMaximo);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaParaTocarSom);

        if (pontosRota != null && pontosRota.Length > 0)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < pontosRota.Length; i++)
            {
                Transform atual = pontosRota[i];
                Transform proximo = pontosRota[(i + 1) % pontosRota.Length];

                if (atual != null)
                {
                    Gizmos.DrawSphere(atual.position, 0.35f);
                    if (proximo != null)
                        Gizmos.DrawLine(atual.position, proximo.position);
                }
            }
        }
    }
}