using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    private GameDataControl gameData;
    public Animator animator;

    private float horizontalInput;
    private bool jumpPressed;
    private float invulnerabilityTimer = 0f;
    private float knockbackTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        gameData = GameDataControl.Instance;
        gameData.ResetGame();
        gameData.TotalPowerUps = GameObject.FindGameObjectsWithTag("powerup").Length;
    }

    void Update()
    {
        ReadInput();
        gameData.AddTime(Time.deltaTime);

        // Se acabó el tiempo
        if (gameData.TimeLeft <= 0f)
        {
            EndGame();
            return;
        }

        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
            if (invulnerabilityTimer <= 0f)
            {
                spriteRenderer.color = Color.white;
            }
        }

        AnimarJugador();
    }

    void FixedUpdate()
    {
        // Durante el empujón no se controla el movimiento horizontal
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            jumpPressed = false;
            return;
        }

        rb.linearVelocity = new Vector2(horizontalInput * gameData.PlayerMoveSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            if (TouchingGround())
            {
                rb.AddForce(Vector2.up * gameData.PlayerJumpForce, ForceMode2D.Impulse);
            }
            jumpPressed = false;
        }
    }

    void LateUpdate()
    {
        if (horizontalInput > 0f)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput < 0f)
        {
            spriteRenderer.flipX = true;
        }
    }

    void WinGame()
    {
        gameData.Win();
        SceneManager.LoadScene("EndLevel");
    }

    public void EndGame()
    {
        gameData.Lose();
        SceneManager.LoadScene("EndLevel");
    }

    private void ReadInput()
    {
        horizontalInput = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            horizontalInput = 1f;
        }
        else if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            horizontalInput = -1f;
        }

        if (keyboard.spaceKey.wasPressedThisFrame ||
            keyboard.wKey.wasPressedThisFrame ||
            keyboard.upArrowKey.wasPressedThisFrame)
        {
            jumpPressed = true;
        }
    }

    private bool TouchingGround()
    {
        Vector2 origin = new Vector2(playerCollider.bounds.center.x, playerCollider.bounds.min.y - 0.02f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.1f);

        return hit.collider != null && hit.collider.CompareTag("Ground");
    }

    // Lo llama el enemigo cuando choca con el player (enemyPosition = posición del enemigo)
    public void TakeDamage(Vector3 enemyPosition)
    {
        if (invulnerabilityTimer > 0f) return;

        invulnerabilityTimer = gameData.InvulnerabilityTime;
        spriteRenderer.color = Color.red;

        bool dead = gameData.LoseLife();
        Debug.Log("Vidas restantes: " + gameData.Lives);

        if (dead)
        {
            EndGame();
            return;
        }

        Knockback(enemyPosition);
    }

    private void Knockback(Vector3 enemyPosition)
    {
        // Empuja en horizontal alejándose del enemigo y un poco hacia arriba
        float direction = transform.position.x >= enemyPosition.x ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * gameData.KnockbackForceX, gameData.KnockbackForceY);
        knockbackTimer = gameData.KnockbackDuration;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("powerup"))
        {
            bool allCollected = gameData.CollectPowerUp();
            Destroy(collision.gameObject);

            if (allCollected)
            {
                WinGame();
            }
        }
    }

    void AnimarJugador()
    {
        animator.SetBool("IsGrounded", TouchingGround());
        animator.SetBool("IsRunning", horizontalInput != 0f);
    }
}
