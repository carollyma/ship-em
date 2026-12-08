using UnityEngine;

public class SergioAnimation : MonoBehaviour
{
    [Header("Animator")]
    public Animator animator;

    [Header("Movement")]
    public float speed;
    public bool isGrounded = true;

    [Header("Combate / Soco")]
    public float alcanceSoco = 2.0f;
    public int danoSoco = 25;
    public float tempoEntreSocos = 0.5f;

    [Header("Estado")]
    private bool isDead = false;
    private float proximoSoco = 0f;

    void Update()
    {
        if (animator == null || isDead)
            return;

        // Mantém o parâmetro Speed do Animator sincronizado com a variável speed
        animator.SetFloat("Speed", speed);

        // Dispara o soco ao clicar com o botão esquerdo do mouse ou tecla F
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F)) && Time.time >= proximoSoco)
        {
            proximoSoco = Time.time + tempoEntreSocos;
            PlayAttack();
        }
    }

    public void PlayAttack()
    {
        if (animator == null || isDead)
            return;

        animator.ResetTrigger("Attack");
        animator.SetTrigger("Attack");

        // Verifica policiais num raio à frente do Sérgio (sem usar colisor físico na mão)
        Vector3 pontoDoSoco = transform.position + transform.forward * 1.0f + Vector3.up * 1.0f;
        Collider[] atingidos = Physics.OverlapSphere(pontoDoSoco, alcanceSoco);

        foreach (Collider col in atingidos)
        {
            Debug.Log("Soco encostou em: " + col.gameObject.name); // Mostra tudo que está na frente do Sérgio
            if (col.gameObject == gameObject)
                continue;

            VidaPolicial policial = col.GetComponent<VidaPolicial>();
            if (policial == null)
                policial = col.GetComponentInParent<VidaPolicial>();

            if (policial != null)
            {
                policial.TomarDano(danoSoco);
                break;
            }
        }
    }

    public void SetMovement(float movementSpeed)
    {
        if (isDead)
            return;

        speed = Mathf.Clamp01(movementSpeed);
    }

    public void SetGrounded(bool grounded)
    {
        if (isDead)
            return;

        isGrounded = grounded;
    }

    public void PlayJump()
    {
        if (animator != null && isGrounded && !isDead)
        {
            animator.SetTrigger("Jump");
        }
    }

    public void PlayDeath()
    {
        if (animator == null || isDead)
            return;

        isDead = true;

        speed = 0f;

        animator.SetFloat("Speed", 0f);
        animator.ResetTrigger("Jump");
        animator.ResetTrigger("Attack");
        animator.SetTrigger("Death");

        Debug.Log("Animação de morte acionada.");
    }
}