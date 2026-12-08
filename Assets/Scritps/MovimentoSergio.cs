using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SergioMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;
    public float velocidadeCorrida = 8f;
    public float velocidadeRotacao = 6f;

    [Header("Pulo e Gravidade")]
    public float alturaPulo = 1.5f;
    public float gravidade = -20f;

    [Header("Empurrão / Atropelamento")]
    public float desaceleracaoEmpurrao = 8f;
    public float tempoBloqueioControle = 0.25f;

    [Header("Animação")]
    public SergioAnimation animacao;

    [Header("Sistema de Vida")]
    public SergioHealth health;

    private CharacterController controller;
    private Vector3 velocidadeVertical;
    private Vector3 velocidadeEmpurrao;
    private float tempoFimBloqueio;
    private bool noChao;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (animacao == null)
            animacao = GetComponent<SergioAnimation>();

        if (health == null)
            health = GetComponent<SergioHealth>();

        if (health != null)
            health.aoMorrer.AddListener(OnSergioMorreu);
    }

    void OnDestroy()
    {
        if (health != null)
            health.aoMorrer.RemoveListener(OnSergioMorreu);
    }

    void Update()
    {
        if (health != null && !health.EstaVivo)
            return;

        // Verifica se Sérgio está no chão
        noChao = controller.isGrounded;

        // Atualiza o estado de contato com o chão
        if (animacao != null)
            animacao.SetGrounded(noChao);

        bool empurrado = velocidadeEmpurrao.sqrMagnitude > 0.01f;
        bool controleBloqueado = Time.time < tempoFimBloqueio;

        if (!controleBloqueado)
        {
            // Verifica o comando de pulo
            Pular();

            // Movimentação horizontal e diagonal
            Movimentar();
        }
        else if (!empurrado)
        {
            if (animacao != null)
                animacao.SetMovement(0f);
        }

        // Aplica o empurrão do atropelamento e reduz suavemente
        AplicarEmpurraoNoFrame();

        // Aplica gravidade e movimentação vertical
        AplicarGravidade();
    }

    public void AplicarEmpurrao(Vector3 impulso)
    {
        velocidadeEmpurrao = new Vector3(impulso.x, 0f, impulso.z);
        tempoFimBloqueio = Time.time + tempoBloqueioControle;

        if (impulso.y > 0f)
        {
            velocidadeVertical.y = impulso.y;
        }
    }

    private void AplicarEmpurraoNoFrame()
    {
        if (velocidadeEmpurrao.sqrMagnitude > 0.01f)
        {
            controller.Move(velocidadeEmpurrao * Time.deltaTime);

            velocidadeEmpurrao = Vector3.Lerp(
                velocidadeEmpurrao,
                Vector3.zero,
                desaceleracaoEmpurrao * Time.deltaTime
            );
        }
        else
        {
            velocidadeEmpurrao = Vector3.zero;
        }
    }

    void Movimentar()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direcao = new Vector3(
            horizontal, 0f, vertical
        ).normalized;

        if (direcao.magnitude >= 0.1f)
        {
            Vector3 frente = Camera.main.transform.forward;
            Vector3 direita = Camera.main.transform.right;

            frente.y = 0f;
            direita.y = 0f;

            frente.Normalize();
            direita.Normalize();

            Vector3 movimento =
                frente * vertical + direita * horizontal;

            movimento.Normalize();

            // Só gira o corpo do Sérgio se ele NÃO estiver apertando S
            if (vertical >= 0f)
            {
                Quaternion rotacaoAlvo =
                    Quaternion.LookRotation(movimento);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    rotacaoAlvo,
                    velocidadeRotacao * Time.deltaTime
                );
            }

            bool correndo = Input.GetKey(KeyCode.LeftShift);

            float velocidadeAtual = correndo
                ? velocidadeCorrida
                : velocidade;

            controller.Move(
                movimento * velocidadeAtual * Time.deltaTime
            );

            // Walking = 0.3 / Running = 0.75
            if (animacao != null)
            {
                animacao.SetMovement(
                    correndo ? 0.75f : 0.3f
                );
            }
        }
        else
        {
            // Sem movimento: Idle
            if (animacao != null)
                animacao.SetMovement(0f);
        }
    }

    void AplicarGravidade()
    {
        noChao = controller.isGrounded;

        if (noChao && velocidadeVertical.y < 0f)
        {
            velocidadeVertical.y = -2f;
        }

        velocidadeVertical.y += gravidade * Time.deltaTime;

        controller.Move(
            velocidadeVertical * Time.deltaTime
        );
    }

    void Pular()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log(
                "SPACE DETECTADO! Shift: " +
                Input.GetKey(KeyCode.LeftShift) +
                " | No chão: " + noChao
            );

            if (noChao)
            {
                velocidadeVertical.y = Mathf.Sqrt(
                    alturaPulo * -2f * gravidade
                );

                if (animacao != null)
                    animacao.PlayJump();
            }
        }
    }

    void OnSergioMorreu()
    {
        Debug.Log("Movimentação do Sérgio bloqueada.");

        if (animacao != null)
            animacao.PlayDeath();

        // Impede qualquer movimentação física
        if (controller != null)
            controller.enabled = false;

        // Impede que os comandos de movimentação continuem
        enabled = false;
    }
}