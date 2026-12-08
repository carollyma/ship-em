using UnityEngine;

public class ClimaPorRegiao : MonoBehaviour
{
    [Header("Referência do Ciclo Dia/Noite")]
    public CicloDiaNoite cicloDiaNoite;

    [Header("Efeitos de Partículas")]
    public ParticleSystem efeitoChuva;
    public ParticleSystem efeitoNeve;

    [Header("Zonas do Mapa (com Box Collider Is Trigger)")]
    public GameObject zonaCidade;
    public GameObject zonaNeve;

    [Header("Configuração da Chuva a Cada X Dias")]
    public int diaAtual = 1;
    public int choverACadaQuantosDias = 2;
    public bool choverODiaTodo = false;
    public float duracaoChuvaSegundos = 45f;
    public float intensidadeMaximaChuva = 1000f;

    [Header("Configuração da Neve")]
    public float intensidadeNeve = 350f;

    private bool naCidade;
    private bool naNeve;
    private bool estavaDeNoite;
    private bool chovendoHoje;
    private int diaAnterior;
    private float cronometroChuva;
    private float intensidadeChuvaAtual;
    private float intensidadeNeveAtual;

    void Start()
    {
        if (zonaCidade != null)
        {
            Collider colCidade = zonaCidade.GetComponent<Collider>();
            if (colCidade != null && colCidade.bounds.Contains(transform.position))
                naCidade = true;
        }

        if (zonaNeve != null)
        {
            Collider colNeve = zonaNeve.GetComponent<Collider>();
            if (colNeve != null && colNeve.bounds.Contains(transform.position))
                naNeve = true;
        }

        if (cicloDiaNoite != null)
            estavaDeNoite = cicloDiaNoite.EstaDeNoite;

        diaAnterior = diaAtual;
        VerificarSeChoveHoje();

        if (efeitoChuva != null)
        {
            var mainChuva = efeitoChuva.main;
            mainChuva.loop = true;

            intensidadeChuvaAtual = (naCidade && !naNeve && chovendoHoje) ? intensidadeMaximaChuva : 0f;
            var emissaoChuva = efeitoChuva.emission;
            emissaoChuva.rateOverTime = intensidadeChuvaAtual;
            efeitoChuva.Play();
        }

        if (efeitoNeve != null)
        {
            var mainNeve = efeitoNeve.main;
            mainNeve.loop = true;

            intensidadeNeveAtual = naNeve ? intensidadeNeve : 0f;
            var emissaoNeve = efeitoNeve.emission;
            emissaoNeve.rateOverTime = intensidadeNeveAtual;
            efeitoNeve.Play();
        }
    }

    void Update()
    {
        if (cicloDiaNoite != null)
        {
            bool noiteAgora = cicloDiaNoite.EstaDeNoite;
            if (estavaDeNoite && !noiteAgora)
            {
                diaAtual++;
            }
            estavaDeNoite = noiteAgora;
        }

        if (diaAtual != diaAnterior)
        {
            diaAnterior = diaAtual;
            VerificarSeChoveHoje();
        }

        if (naCidade && !naNeve && chovendoHoje)
        {
            if (efeitoChuva != null && !efeitoChuva.isPlaying)
                efeitoChuva.Play();

            if (!choverODiaTodo)
            {
                cronometroChuva -= Time.deltaTime;
                if (cronometroChuva <= 0f)
                    chovendoHoje = false;
            }

            float alvoChuva = chovendoHoje ? intensidadeMaximaChuva : 0f;
            AtualizarEmissao(efeitoChuva, ref intensidadeChuvaAtual, alvoChuva, intensidadeMaximaChuva);
        }
        else
        {
            AtualizarEmissao(efeitoChuva, ref intensidadeChuvaAtual, 0f, intensidadeMaximaChuva);
        }

        if (naNeve && efeitoNeve != null && !efeitoNeve.isPlaying)
            efeitoNeve.Play();

        float alvoNeve = naNeve ? intensidadeNeve : 0f;
        AtualizarEmissao(efeitoNeve, ref intensidadeNeveAtual, alvoNeve, intensidadeNeve);
    }

    void VerificarSeChoveHoje()
    {
        if (choverACadaQuantosDias <= 0)
        {
            chovendoHoje = false;
            return;
        }

        if (diaAtual % choverACadaQuantosDias == 0)
        {
            chovendoHoje = true;
            cronometroChuva = duracaoChuvaSegundos;
        }
        else
        {
            chovendoHoje = false;
        }
    }

    void AtualizarEmissao(ParticleSystem sistema, ref float valorAtual, float alvo, float maximo)
    {
        if (sistema == null) return;

        valorAtual = Mathf.MoveTowards(valorAtual, alvo, (maximo / 3f) * Time.deltaTime);
        var emissao = sistema.emission;
        emissao.rateOverTime = valorAtual;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (zonaCidade != null && (other.gameObject == zonaCidade || other.transform.IsChildOf(zonaCidade.transform)))
            naCidade = true;

        if (zonaNeve != null && (other.gameObject == zonaNeve || other.transform.IsChildOf(zonaNeve.transform)))
            naNeve = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (zonaCidade != null && (other.gameObject == zonaCidade || other.transform.IsChildOf(zonaCidade.transform)))
            naCidade = false;

        if (zonaNeve != null && (other.gameObject == zonaNeve || other.transform.IsChildOf(zonaNeve.transform)))
            naNeve = false;
    }
}