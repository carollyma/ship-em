
using UnityEngine;

public class SergioAudioAnimation : MonoBehaviour
{
    [Header("Fonte de Áudio")]
    public AudioSource effectsSource;

    [Header("Sons dos Passos")]
    public AudioClip walkingStep;
    public AudioClip runningStep;

    [Header("Controle da Animação")]
    public Animator animator;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        if (animator == null || effectsSource == null)
            return;

        float velocidade = animator.GetFloat("Speed");

        if (velocidade <= 0.1f && effectsSource.isPlaying)
        {
            effectsSource.Stop();
        }
    }

    public void PlayWalkingStep()
    {
        if (animator == null || effectsSource == null || walkingStep == null)
            return;

        if (animator.GetFloat("Speed") > 0.1f)
        {
            effectsSource.PlayOneShot(walkingStep);
        }
    }

    public void PlayRunningStep()
    {
        if (animator == null || effectsSource == null || runningStep == null)
            return;

        if (animator.GetFloat("Speed") > 0.1f)
        {
            effectsSource.PlayOneShot(runningStep);
        }
    }
}
