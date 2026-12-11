using UnityEngine;

public class SorteadorPresets : MonoBehaviour
{
    [Header("CONEXAO")]
    public GerenciadorMapaRun gerenciadorMapa;

    [Header("CONFIGURACAO DO SORTEIO")]
    public int totalDePresets = 3;

    private void Start()
    {
        SortearPreset();
    }

    public void SortearPreset()
    {
        if (gerenciadorMapa == null)
        {
            gerenciadorMapa = GerenciadorMapaRun.Instance;
        }

        if (gerenciadorMapa != null)
        {
            int presetSorteado = Random.Range(1, totalDePresets + 1);
            Debug.Log("Preset sorteado: " + presetSorteado);

            gerenciadorMapa.IniciarRun(presetSorteado);
        }
        else
        {
            Debug.LogWarning("GerenciadorMapaRun não encontrado na cena!");
        }
    }
}