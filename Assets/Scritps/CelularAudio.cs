
using UnityEngine;

public class CelularAudio : MonoBehaviour
{
    [Header("Audio do Celular")]
    public AudioSource audioSource;
    public AudioClip notificacaoMensagem;

    public void PlayNotificacaoMensagem()
    {
        if (audioSource == null || notificacaoMensagem == null)
            return;

        audioSource.PlayOneShot(notificacaoMensagem);
    }
}
