using UnityEngine;

public class CicloDiaNoite : MonoBehaviour
{
    public Light Sol;
    public Material SkyboxDia;
    public Material SkyboxEntardecer;
    public Material SkyboxNoite;

    [Tooltip("Tempo em segundos para completar 1 dia inteiro (ex: 180 = 3 minutos)")]
    public float duracaoDoDia = 180f;
    public bool EstaDeNoite = false;
    public bool usarNeblinaSuave = true;

    private float tempo;
    private Material skyboxDiaInstancia;
    private Material skyboxEntardecerInstancia;
    private Material skyboxNoiteInstancia;
    public float AnguloAtual { get; private set; }

    void Start()
    {
        if (SkyboxDia != null)
            skyboxDiaInstancia = new Material(SkyboxDia);

        if (SkyboxEntardecer != null)
            skyboxEntardecerInstancia = new Material(SkyboxEntardecer);

        if (SkyboxNoite != null)
            skyboxNoiteInstancia = new Material(SkyboxNoite);

        if (usarNeblinaSuave)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0012f;
        }
    }

    void Update()
    {
        tempo += Time.deltaTime;
        tempo %= duracaoDoDia;

        float angulo = (tempo / duracaoDoDia) * 360f;
        AnguloAtual = angulo;
        EstaDeNoite = angulo >= 180f;

        Material ceuAlvo = skyboxDiaInstancia;
        Color corCeu = Color.white;
        float brilhoCeu = 1f;

        if (!EstaDeNoite)
        {
            // DIA E ENTARDECER (0° a 180°)
            if (angulo >= 140f && skyboxEntardecerInstancia != null)
            {
                ceuAlvo = skyboxEntardecerInstancia;

                if (angulo < 155f)
                {
                    // Entrando suavemente no entardecer
                    float t = Mathf.SmoothStep(0f, 1f, (angulo - 140f) / 15f);
                    corCeu = Color.Lerp(new Color(1f, 0.85f, 0.75f), Color.white, t);
                    brilhoCeu = Mathf.Lerp(0.75f, 1f, t);
                }
                else
                {
                    // Escurecendo aos poucos para virar noite
                    float t = Mathf.SmoothStep(0f, 1f, (angulo - 155f) / 25f);
                    corCeu = Color.Lerp(Color.white, new Color(0.2f, 0.25f, 0.45f), t);
                    brilhoCeu = Mathf.Lerp(1f, 0.2f, t);
                }
            }
            else
            {
                ceuAlvo = skyboxDiaInstancia;

                if (angulo < 25f)
                {
                    // Amanhecer clareando aos poucos
                    float t = Mathf.SmoothStep(0f, 1f, angulo / 25f);
                    corCeu = Color.Lerp(new Color(0.75f, 0.8f, 0.95f), Color.white, t);
                    brilhoCeu = Mathf.Lerp(0.3f, 1f, t);
                }
                else if (angulo > 115f)
                {
                    // Começando a ficar alaranjado antes do entardecer
                    float t = Mathf.SmoothStep(0f, 1f, (angulo - 115f) / 25f);
                    corCeu = Color.Lerp(Color.white, new Color(1f, 0.75f, 0.58f), t);
                    brilhoCeu = Mathf.Lerp(1f, 0.75f, t);
                }
            }
        }
        else
        {
            // NOITE (180° a 360°)
            ceuAlvo = skyboxNoiteInstancia != null ? skyboxNoiteInstancia : skyboxDiaInstancia;

            if (angulo < 200f)
            {
                // Estrelas e lua aparecendo aos poucos
                float t = Mathf.SmoothStep(0f, 1f, (angulo - 180f) / 20f);
                corCeu = Color.Lerp(new Color(0.35f, 0.42f, 0.65f), Color.white, t);
                brilhoCeu = Mathf.Lerp(0.2f, 1f, t);
            }
            else if (angulo > 335f)
            {
                // Preparando para o amanhecer
                float t = Mathf.SmoothStep(0f, 1f, (angulo - 335f) / 25f);
                corCeu = Color.Lerp(Color.white, new Color(0.55f, 0.65f, 0.9f), t);
                brilhoCeu = Mathf.Lerp(1f, 0.3f, t);
            }
        }

        // Troca o material do céu apenas quando necessário
        if (ceuAlvo != null && RenderSettings.skybox != ceuAlvo)
        {
            RenderSettings.skybox = ceuAlvo;
            DynamicGI.UpdateEnvironment();
        }

        if (ceuAlvo != null)
        {
            if (ceuAlvo.HasProperty("_TintColor"))
                ceuAlvo.SetColor("_TintColor", corCeu);
            else if (ceuAlvo.HasProperty("_Tint"))
                ceuAlvo.SetColor("_Tint", corCeu);

            if (ceuAlvo.HasProperty("_Exposure"))
                ceuAlvo.SetFloat("_Exposure", brilhoCeu);
        }

        // Movimento e cor da luz do Sol
        float intensidade = Mathf.Clamp01(Mathf.Sin(angulo * Mathf.Deg2Rad));

        if (Sol != null)
        {
            Sol.transform.rotation = Quaternion.Euler(angulo, 170f, 0f);
            Sol.intensity = intensidade * 1.2f;
            Sol.color = Color.Lerp(new Color(1f, 0.52f, 0.22f), Color.white, intensidade);
        }

        // Luz ambiente e neblina do horizonte sincronizadas
        Color luzAmbiente = Color.Lerp(new Color(0.08f, 0.10f, 0.22f), new Color(0.8f, 0.8f, 0.8f), intensidade);
        RenderSettings.ambientLight = luzAmbiente;

        if (usarNeblinaSuave)
        {
            Color corNeblinaNoite = new Color(0.07f, 0.09f, 0.18f);
            Color corNeblinaTarde = new Color(0.85f, 0.55f, 0.38f);
            Color corNeblinaDia = new Color(0.65f, 0.80f, 0.95f);

            if (EstaDeNoite)
                RenderSettings.fogColor = corNeblinaNoite;
            else if (angulo >= 130f)
                RenderSettings.fogColor = Color.Lerp(corNeblinaTarde, corNeblinaNoite, (angulo - 130f) / 50f);
            else
                RenderSettings.fogColor = Color.Lerp(corNeblinaTarde, corNeblinaDia, Mathf.Clamp01(angulo / 40f));
        }
    }

    public void AvancarParaManha()
    {
        tempo = duracaoDoDia * 0.15f;
        EstaDeNoite = false;
    }
}