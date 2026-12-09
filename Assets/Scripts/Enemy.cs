using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Vector3 initialPosition, finalDestination;
    public Vector3 endPosition;
    private SpriteRenderer spriteRenderer;
    private GameDataControl gameData;
    private bool movingToEnd;

    void Start()
    {
        gameData = GameDataControl.Instance;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        initialPosition = transform.position;
        movingToEnd = true;
    }

    void Update()
    {
        MoveEnemy();
    }

    void FixedUpdate()
    {
        spriteRenderer.flipX = !movingToEnd;
    }

    private void MoveEnemy()
    {
        finalDestination = movingToEnd ? endPosition : initialPosition;
        transform.position = Vector3.MoveTowards(transform.position, finalDestination, gameData.EnemySpeed * Time.deltaTime);

        if (transform.position == endPosition) movingToEnd = false;
        else if (transform.position == initialPosition) movingToEnd = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        DamagePlayer(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision);
    }

    private void DamagePlayer(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(transform.position);
        }
    }
}
