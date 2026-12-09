using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class SomVeiculo : MonoBehaviour
{
    [Header("Referências")]
    public Rigidbody rbVeiculo;
    [Tooltip("Opcional: arraste o script de controle do veículo para saber se o motor está ligado/ocupado.")]
    public MonoBehaviour controllerVeiculo;

    [Header("Fontes de Áudio (AudioSources)")]
    [Tooltip("AudioSource configurado com Loop = true para o ronco contínuo do motor.")]
    public AudioSource audioMotor;
    [Tooltip("AudioSource para efeitos pontuais (buzina, ligar motor, etc).")]
    public AudioSource audioEfeitos;
    [Tooltip("Opcional: AudioSource em Loop para o bipe de marcha à ré (caminhão).")]
    public AudioSource audioRe;

    [Header("Clipes de Áudio")]
    public AudioClip somMotorLoop;
    public AudioClip somBuzina;
    public AudioClip somBipeRe;
    public AudioClip somLigarMotor;

    [Header("Curva do Motor (Pitch e Volume)")]
    public float velocidadeMaximaKmh = 80f;
    [Range(0.5f, 1.5f)] public float pitchMinimoMarchaLenta = 0.75f;
    [Range(1.0f, 3.0f)] public float pitchMaximoAceleracao = 1.85f;
    [Range(0f, 1f)] public float volumeMinimo = 0.25f;
    [Range(0f, 1f)] public float volumeMaximo = 0.85f;
    public float suavizacaoPitch = 6f;

    [Header("Configuração de Ré")]
    public bool temBipeDeRe = true; // True para Caminhão, False para Carro

    private bool motorEstavaAtivo = false;

    private void Awake()
    {
        if (rbVeiculo == null)
            rbVeiculo = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (audioMotor != null && somMotorLoop != null)
        {
            audioMotor.clip = somMotorLoop;
            audioMotor.loop = true;
            audioMotor.spatialBlend = 1f; // Som 3D no mundo
        }

        if (audioRe != null && somBipeRe != null)
        {
            audioRe.clip = somBipeRe;
            audioRe.loop = true;
            audioRe.spatialBlend = 1f;
        }
    }

    private void Update()
    {
        bool veiculoAtivo = (controllerVeiculo == null) || controllerVeiculo.enabled;

        // Toca som de ignição ao entrar no veículo
        if (veiculoAtivo && !motorEstavaAtivo)
        {
            if (audioEfeitos != null && somLigarMotor != null)
                audioEfeitos.PlayOneShot(somLigarMotor);

            if (audioMotor != null && !audioMotor.isPlaying && somMotorLoop != null)
                audioMotor.Play();
        }
        else if (!veiculoAtivo && motorEstavaAtivo)
        {
            if (audioMotor != null && audioMotor.isPlaying)
                audioMotor.Stop();

            if (audioRe != null && audioRe.isPlaying)
                audioRe.Stop();
        }

        motorEstavaAtivo = veiculoAtivo;

        if (!veiculoAtivo) return;

        AtualizarSomMotor();
        AtualizarSomRe();
        VerificarBuzina();
    }

    private void AtualizarSomMotor()
    {
        if (audioMotor == null || rbVeiculo == null) return;

        float velocidadeKmh = rbVeiculo.linearVelocity.magnitude * 3.6f;
        float fatorVelocidade = Mathf.Clamp01(velocidadeKmh / Mathf.Max(1f, velocidadeMaximaKmh));

        // Dá um leve ganho de giro se o jogador estiver segurando W ou S mesmo arrancando
        float aceleradorExtra = 0f;
        if (Keyboard.current != null && (Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed))
            aceleradorExtra = 0.15f;

        float fatorTotal = Mathf.Clamp01(fatorVelocidade + aceleradorExtra);

        float pitchAlvo = Mathf.Lerp(pitchMinimoMarchaLenta, pitchMaximoAceleracao, fatorTotal);
        float volumeAlvo = Mathf.Lerp(volumeMinimo, volumeMaximo, fatorTotal);

        audioMotor.pitch = Mathf.Lerp(audioMotor.pitch, pitchAlvo, suavizacaoPitch * Time.deltaTime);
        audioMotor.volume = Mathf.Lerp(audioMotor.volume, volumeAlvo, suavizacaoPitch * Time.deltaTime);
    }

    private void AtualizarSomRe()
    {
        if (!temBipeDeRe || audioRe == null || rbVeiculo == null) return;

        // Verifica se o veículo está se movendo para trás em relação à própria frente
        float velocidadeFrente = Vector3.Dot(rbVeiculo.linearVelocity, transform.forward);
        bool dandoRe = velocidadeFrente < -0.5f ||
                       (Keyboard.current != null && Keyboard.current.sKey.isPressed && velocidadeFrente <= 0.1f);

        if (dandoRe && !audioRe.isPlaying)
            audioRe.Play();
        else if (!dandoRe && audioRe.isPlaying)
            audioRe.Stop();
    }

    private void VerificarBuzina()
    {
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            if (audioEfeitos != null && somBuzina != null)
                audioEfeitos.PlayOneShot(somBuzina);
        }
    }
}