using UnityEngine;

public class PlayerGlide : MonoBehaviour
{
    [Header("Glide Config")]
    [SerializeField] private string glideInput = "Vertical";
    [SerializeField] private float glideGravityScale = 0.4f;
    [SerializeField] private float maxFallSpeed = -3f;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private Animator animator;   // ← Añadido

    private Rigidbody2D rb;
    private float normalGravity;

    private bool canGlide = false;
    private bool glideActivated = false;

    private bool glideInputWasPressed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        normalGravity = rb.gravityScale;

        if (playerJump == null)
            playerJump = GetComponent<PlayerJump>();

        if (animator == null)
            animator = GetComponent<Animator>(); // ← Añadido
    }

    void Update()
    {
        bool isGrounded = playerJump.IsGrounded();
        float glideAxis = Input.GetAxisRaw(glideInput);

        bool glidePressed = glideAxis > 0.5f;

        // --- 1. Reset al tocar el suelo ---
        if (isGrounded)
        {
            canGlide = false;
            glideActivated = false;
            glideInputWasPressed = false;
            rb.gravityScale = normalGravity;
            animator.SetBool("isGliding", false); // ← Reset animación
            return;
        }

        // --- 2. Detectar soltado de ↑ ---
        if (!glidePressed && glideInputWasPressed)
        {
            canGlide = true;
        }

        glideInputWasPressed = glidePressed;

        // --- 3. Activar planeo ---
        if (canGlide && glidePressed)
        {
            glideActivated = true;
        }

        // --- 4. Desactivar planeo al soltar ---
        if (!glidePressed)
        {
            glideActivated = false;
        }

        // Animación de planeo
        animator.SetBool("isGliding", glideActivated);

        // --- 5. Aplicar comportamiento ---
        if (glideActivated)
            ActivarGlide();
        else
            DesactivarGlide();

        LimitarVelocidadCaida();
    }

    void ActivarGlide()
    {
        rb.gravityScale = glideGravityScale;
    }

    void DesactivarGlide()
    {
        rb.gravityScale = normalGravity;
    }

    void LimitarVelocidadCaida()
    {
        if (glideActivated && rb.linearVelocity.y < maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);
        }
    }
}
