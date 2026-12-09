using UnityEngine;

public class GameDataControl : MonoBehaviour
{
    public static GameDataControl Instance { get; private set; }

    [Header("Jugador")]
    [SerializeField] private float playerMoveSpeed = 5f;
    [SerializeField] private float playerJumpForce = 5f;
    [SerializeField] private int initialLives = 3;
    [SerializeField] private float invulnerabilityTime = 1.5f;
    [SerializeField] private float knockbackForceX = 6f;
    [SerializeField] private float knockbackForceY = 4f;
    [SerializeField] private float knockbackDuration = 0.25f;

    [Header("Enemigos")]
    [SerializeField] private float enemySpeed = 2f;

    [Header("Nivel y puntuación")]
    [SerializeField] private float levelTime = 60f;
    [SerializeField] private int pointsPerPowerUp = 100;
    [SerializeField] private int pointsPerLife = 100;
    [SerializeField] private int pointsPerSecondLeft = 10;

    // Estado de la partida
    private int lives;
    private float timeWasted;
    private int score;
    private bool hasWon;
    private int collectedPowerUps;
    private int totalPowerUps;

    // Configuración (solo lectura desde otros scripts)
    public float PlayerMoveSpeed => playerMoveSpeed;
    public float PlayerJumpForce => playerJumpForce;
    public float InvulnerabilityTime => invulnerabilityTime;
    public float KnockbackForceX => knockbackForceX;
    public float KnockbackForceY => knockbackForceY;
    public float KnockbackDuration => knockbackDuration;
    public float EnemySpeed => enemySpeed;
    public float LevelTime => levelTime;

    // Estado de la partida
    public int Lives => lives;
    public float TimeWasted => timeWasted;
    public float TimeLeft => Mathf.Max(0f, levelTime - timeWasted);
    // Puntuación que se guardaría si ganaras ahora: puntos de power ups + bonus por vidas y tiempo sobrante
    public int CurrentScore => score + lives * pointsPerLife + (int)TimeLeft * pointsPerSecondLeft;
    public int Score { get => score; set => score = value; }
    public bool HasWon { get => hasWon; set => hasWon = value; }
    public int CollectedPowerUps => collectedPowerUps;
    public int TotalPowerUps { get => totalPowerUps; set => totalPowerUps = value; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        ResetGame();
    }

    // Se llama al empezar el nivel
    public void ResetGame()
    {
        lives = initialLives;
        timeWasted = 0f;
        score = 0;
        hasWon = false;
        collectedPowerUps = 0;
    }

    public void AddTime(float deltaTime)
    {
        timeWasted += deltaTime;
    }

    public void AddLife()
    {
        lives++;
    }

    // Resta una vida. Devuelve true si el jugador se ha quedado sin vidas
    public bool LoseLife()
    {
        lives--;
        return lives <= 0;
    }

    // Suma los puntos del power up. Devuelve true si ya se han cogido todos
    public bool CollectPowerUp()
    {
        collectedPowerUps++;
        score += pointsPerPowerUp;
        return collectedPowerUps >= totalPowerUps;
    }

    public void Win()
    {
        score = CurrentScore;
        hasWon = true;
    }

    public void Lose()
    {
        hasWon = false;
    }
}
