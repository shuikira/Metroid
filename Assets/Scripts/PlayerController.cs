using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;

    private float horizontalInput;
    private bool jumpPressed;
    private GameDataControl gameData;
    public Animator animator;

    [SerializeField] private int numLives = 3;
    [SerializeField] private float timeLevel = 60f;
    private float timeWasted = 0f;
    private int score = 0;

    [SerializeField] private float invulnerabilityTime = 1.5f;
    private float invulnerabilityTimer = 0f;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        gameData = GameObject.Find("GameDataControl").GetComponent<GameDataControl>();
    }

    void Update()
    {
        ReadInput();
        timeWasted += Time.deltaTime;

        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }

        AnimarJugador();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            if (TouchingGround())
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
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
        score = numLives * 100 + (int)(timeLevel - timeWasted);
        gameData.Score = score;
        gameData.HasWon = true;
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

    public void EndGame()
    {
        gameData.HasWon = false;
        SceneManager.LoadScene("EndLevel");
    }

    // Lo llama el enemigo cuando choca con el player
    public void TakeDamage()
    {
        if (invulnerabilityTimer > 0f) return;

        numLives--;
        invulnerabilityTimer = invulnerabilityTime;
        Debug.Log("Vidas restantes: " + numLives);

        if (numLives <= 0)
        {
            EndGame();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Goal"))
        {
            WinGame();
        }
        else if (collision.CompareTag("powerup"))
        {
            numLives++;
            Debug.Log("Vidas restantes: " + numLives);
            Destroy(collision.gameObject);
        }
    }
    void AnimarJugador()
    {
        animator.SetBool("IsGrounded", TouchingGround());
        animator.SetBool("IsRunning", horizontalInput != 0f);
    }
}
