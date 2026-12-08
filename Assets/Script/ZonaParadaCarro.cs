using UnityEngine;

public class ZonaParadaCarro : MonoBehaviour
{
    [Tooltip("Arraste aqui o objeto que tem o script VerificarSemafaro desta via")]
    public VerificarSemafaro semaforo;

    public bool PodePassar()
    {
        if (semaforo == null)
            return true;

        return semaforo.PodeCarroPassar;
    }

    public bool MesmaDirecao(Transform carro)
    {
        // A seta azul (eixo Z) deste objeto deve apontar no sentido da rua
        return Vector3.Dot(carro.forward, transform.forward) > 0.3f;
    }
}