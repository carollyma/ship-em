using UnityEngine;
using System.Collections;

public class VerificarSemafaro : MonoBehaviour
{
    [Header("Luzes do Semáforo")]
    public Light luzVerde;
    public Light luzAmarela;
    public Light luzVermelha;

    [Header("Tempos (em segundos)")]
    public float tempoVerde = 8f;
    public float tempoAmarelo = 2f;
    public float tempoVermelho = 8f;

    [Header("Começar no vermelho? (Útil para cruzamentos)")]
    public bool comecarVermelho = false;

    public bool PodeCarroPassar { get; private set; }
    public bool PodePedestreAtravessar { get; private set; }

    void Start()
    {
        StartCoroutine(CicloSemaforo());
    }

    IEnumerator CicloSemaforo()
    {
        if (comecarVermelho)
        {
            MudarLuz(false, false, true);
            yield return new WaitForSeconds(tempoVermelho);
        }

        while (true)
        {
            // Verde
            MudarLuz(true, false, false);
            yield return new WaitForSeconds(tempoVerde);

            // Amarelo
            MudarLuz(false, true, false);
            yield return new WaitForSeconds(tempoAmarelo);

            // Vermelho
            MudarLuz(false, false, true);
            yield return new WaitForSeconds(tempoVermelho);
        }
    }

    void MudarLuz(bool verde, bool amarelo, bool vermelho)
    {
        PodeCarroPassar = verde;
        PodePedestreAtravessar = vermelho;

        if (luzVerde != null) luzVerde.enabled = verde;
        if (luzAmarela != null) luzAmarela.enabled = amarelo;
        if (luzVermelha != null) luzVermelha.enabled = vermelho;
    }
}