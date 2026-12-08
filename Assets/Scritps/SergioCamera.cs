using UnityEngine;

public class SergioCamera : MonoBehaviour
{
    [Header("Alvo")]
    public Transform sergio;

    [Header("Sensibilidade e Suavização")]
    [Range(0.5f, 15f)]
    public float sensibilidadeSeguir = 6f;

    [Tooltip("Quanto maior o número, mais lento e suave é o giro da câmera")]
    [Range(0.05f, 1.5f)]
    public float suavizacaoGiro = 0.5f;

    private Vector3 deslocamentoLocal;
    private float anguloAtualY;
    private float velocidadeGiroAtual;
    private float inclinacaoInicialX;
    private float diferencaAnguloY;

    void Start()
    {
        if (sergio == null) return;

        // Mantém a posição e o ângulo exatos em que você deixou a câmera na cena
        Quaternion rotacaoBaseSergio = Quaternion.Euler(0f, sergio.eulerAngles.y, 0f);
        deslocamentoLocal = Quaternion.Inverse(rotacaoBaseSergio) * (transform.position - sergio.position);

        anguloAtualY = transform.eulerAngles.y;
        inclinacaoInicialX = transform.eulerAngles.x;
        diferencaAnguloY = Mathf.DeltaAngle(sergio.eulerAngles.y, transform.eulerAngles.y);
    }

    void LateUpdate()
    {
        if (sergio == null) return;

        float vertical = Input.GetAxisRaw("Vertical");
        if (vertical >= -0.1f)
        {
            float anguloAlvoY = sergio.eulerAngles.y + diferencaAnguloY;

            // SmoothDampAngle cria aceleração e desaceleração gradual (tira o tranco do A/D)
            anguloAtualY = Mathf.SmoothDampAngle(
                anguloAtualY,
                anguloAlvoY,
                ref velocidadeGiroAtual,
                suavizacaoGiro
            );
        }
        else
        {
            velocidadeGiroAtual = 0f;
        }

        Quaternion rotacaoHorizontal = Quaternion.Euler(0f, anguloAtualY, 0f);
        Vector3 posicaoDesejada = sergio.position + (rotacaoHorizontal * deslocamentoLocal);

        transform.position = Vector3.Lerp(
            transform.position,
            posicaoDesejada,
            sensibilidadeSeguir * Time.deltaTime
        );

        transform.rotation = Quaternion.Euler(inclinacaoInicialX, anguloAtualY, 0f);
    }
}
