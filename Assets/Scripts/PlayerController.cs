using UnityEngine;
using UnityEngine.InputSystem;

public class MoveFoward : MonoBehaviour
{

    public float velocidad = 5f; // Velocidad de movimiento
    private float inputHorizontal; // Variable para almacenar la entrada horizontal
    public Rigidbody2D rb; // Referencia al Rigidbody2D del objeto
    private SpriteRenderer spriteRenderer; // Referencia al SpriteRenderer del objeto
    public float salto; // Fuerza del salto
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        inputHorizontal = LeerMovimientoHorizontal();
        rb.linearVelocity = new Vector2(inputHorizontal * velocidad, rb.linearVelocity.y);
    }

    float LeerMovimientoHorizontal()
    {
        float direccion = 0f;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
            {
                direccion = -1f;
                spriteRenderer.flipX = true; // Voltear el sprite horizontalmente
            }
            else if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
            {
                direccion = 1f;
                spriteRenderer.flipX = false; // Restaurar la orientación original del sprite
            }
            else if (keyboard.spaceKey.wasPressedThisFrame && EstaEnElSuelo())
            {
                    rb.AddForce(Vector2.up * salto, ForceMode2D.Impulse);
            }
        }

        Gamepad gamepad = Gamepad.current;
        if (gamepad != null && gamepad.leftStick.ReadValue().x > 0.1f)
        {
            direccion = gamepad.leftStick.ReadValue().x;
        }
        rb.linearVelocity = new Vector2(direccion * velocidad, rb.linearVelocity.y);

        return direccion;
    }

    bool EstaEnElSuelo()
    {
        //Con un raycast detectamos si el jugador está tocando el suelo
        Collider2D colliderPlayer = GetComponent<Collider2D>();
        Vector2 origen = new Vector2(colliderPlayer.bounds.center.x, colliderPlayer.bounds.min.y-0.02f);
        RaycastHit2D hit = Physics2D.Raycast(transform.position + new Vector3(0, -2f, 0), Vector2.down, 0.2f);
        
        if (hit.collider != null)
        {
            return true;
        }
        return false;
    }
}
