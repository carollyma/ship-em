using UnityEngine;

public class ControlePostes : MonoBehaviour
{
    [Header("Configuração da luz")]
    public Light luz_Poste;

    [Header("Horário")]
    [Range(0f, 1f)]
    public float limiteParaAcender = 0.25f;

    [Range(0f, 1f)]
    public float limiteParaApagar = 0.35f;

    [Header("Intensidade e Alcance")]
    public float intensidadeNoite = 70f;
    public float distanciaMaximaCamera = 90f;

    private CicloDiaNoite ciclo;
    private Transform cameraPrincipal;
    private bool estaAceso = false;

    void Start()
    {
        ciclo = FindFirstObjectByType<CicloDiaNoite>();

        if (Camera.main != null)
            cameraPrincipal = Camera.main.transform;

        if (luz_Poste == null)
            luz_Poste = GetComponentInChildren<Light>();

        if (luz_Poste == null)
        {
            Debug.LogWarning("Nenhuma Point Light encontrada no poste!");
        }
    }

    void Update()
    {
        if (ciclo == null || luz_Poste == null)
            return;

        float intensidadeSol = Mathf.Clamp01(
            Mathf.Sin(ciclo.AnguloAtual * Mathf.Deg2Rad)
        );

        if (!estaAceso && intensidadeSol < limiteParaAcender)
            estaAceso = true;
        else if (estaAceso && intensidadeSol > limiteParaApagar)
            estaAceso = false;

        bool pertoDaCamera = true;
        if (cameraPrincipal != null)
        {
            float distSqr = (transform.position - cameraPrincipal.position).sqrMagnitude;
            pertoDaCamera = distSqr <= (distanciaMaximaCamera * distanciaMaximaCamera);
        }

        bool deveLigar = estaAceso && pertoDaCamera;
        luz_Poste.enabled = deveLigar;

        if (deveLigar)
            luz_Poste.intensity = intensidadeNoite;
    }
}