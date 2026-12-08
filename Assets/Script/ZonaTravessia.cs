using UnityEngine;

public class ZonaTravessia : MonoBehaviour
{
    [Tooltip("Arraste aqui o objeto que tem o script VerificarSemafaro desta rua")]
    public VerificarSemafaro semaforo;

    public bool PodeAtravessar()
    {
        if (semaforo == null)
            return true;

        return semaforo.PodePedestreAtravessar;
    }

    public bool EstaIndoParaRua(Transform npc)
    {
        // A seta azul (Z) deste objeto deve apontar na direção da rua
        return Vector3.Dot(npc.forward, transform.forward) > 0.2f;
    }
}