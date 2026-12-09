using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MiraCombateSergio : MonoBehaviour
{
    [Header("Referências")]
    public Camera cameraPrincipal;
    public Animator animatorSergio;
    [Tooltip("Opcional: Imagem de mira (Crosshair) no CanvasHUD que aparece ao segurar o botão direito.")]
    public GameObject iconeMiraUI;

    [Header("Rotação ao Mirar")]
    [Tooltip("Velocidade com que o Sérgio gira para acompanhar a mira.")]
    public float velocidadeGiroMira = 18f;
    [Tooltip("Se marcado, o Sérgio também gira na direção da câmera no momento exato em que der o soco sem mirar.")]
    public bool girarParaCameraAoSocar = true;

    [Header("Zoom Suave da Câmera (Opcional)")]
    public bool ativarZoomAoMirar = true;
    public float fovNormal = 60f;
    public float fovMirando = 48f;
    public float velocidadeZoom = 10f;

    public bool EstaMirando { get; private set; }

    private void Start()
    {
        if (cameraPrincipal == null)
            cameraPrincipal = Camera.main;

        if (animatorSergio == null)
            animatorSergio = GetComponentInChildren<Animator>();

        if (cameraPrincipal != null)
            fovNormal = cameraPrincipal.fieldOfView;

        if (iconeMiraUI != null)
            iconeMiraUI.SetActive(false);
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        // Não mira se o inventário estiver aberto
        if (InventarioUIController.Instancia != null && InventarioUIController.Instancia.EstaAberto)
        {
            EstaMirando = false;
            AtualizarVisualMira();
            return;
        }

        // Segura botão direito para mirar
        EstaMirando = Mouse.current.rightButton.isPressed;
        AtualizarVisualMira();

        // Verifica se está mirando OU se acabou de clicar para socar
        bool clicouSoco = Mouse.current.leftButton.wasPressedThisFrame && girarParaCameraAoSocar;

        if (EstaMirando || clicouSoco)
        {
            AlinharComDirecaoDaCamera(clicouSoco && !EstaMirando);
        }
    }

    private void AlinharComDirecaoDaCamera(bool giroInstantaneo)
    {
        if (cameraPrincipal == null) return;

        // Pega a direção para onde a câmera aponta no plano horizontal (ignora inclinação para cima/baixo)
        Vector3 direcaoCamera = cameraPrincipal.transform.forward;
        direcaoCamera.y = 0f;

        if (direcaoCamera.sqrMagnitude < 0.001f) return;
        direcaoCamera.Normalize();

        Quaternion rotacaoAlvo = Quaternion.LookRotation(direcaoCamera, Vector3.up);

        if (giroInstantaneo)
            transform.rotation = rotacaoAlvo;
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, velocidadeGiroMira * Time.deltaTime);
    }

    private void AtualizarVisualMira()
    {
        if (iconeMiraUI != null && iconeMiraUI.activeSelf != EstaMirando)
            iconeMiraUI.SetActive(EstaMirando);

        if (animatorSergio != null)
        {
            // Se você tiver um parâmetro bool "Mirando" no Animator, ele ativa a postura de guarda
            foreach (var param in animatorSergio.parameters)
            {
                if (param.name == "Mirando" && param.type == AnimatorControllerParameterType.Bool)
                {
                    animatorSergio.SetBool("Mirando", EstaMirando);
                    break;
                }
            }
        }

        if (ativarZoomAoMirar && cameraPrincipal != null)
        {
            float fovAlvo = EstaMirando ? fovMirando : fovNormal;
            cameraPrincipal.fieldOfView = Mathf.Lerp(cameraPrincipal.fieldOfView, fovAlvo, velocidadeZoom * Time.deltaTime);
        }
    }
}