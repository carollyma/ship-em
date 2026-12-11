using UnityEngine;

public class GatilhoEntrega : MonoBehaviour
{
    public string idPonto = "Pizza";

    private void OnTriggerEnter(Collider other)
    {
        bool ehJogador = other.CompareTag("Player")
                      || other.transform.root.CompareTag("Player")
                      || other.GetComponentInParent<CharacterController>() != null;

        if (ehJogador && GerenciadorMapaRun.Instance != null)
        {
            GerenciadorMapaRun.Instance.ConcluirEntrega(idPonto.Trim());
            Debug.Log("Entrega concluída: " + idPonto);
            gameObject.SetActive(false);
        }
    }
}