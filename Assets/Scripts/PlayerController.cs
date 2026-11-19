using UnityEngine;
using UnityEngine.InputSystem;

public class MoveFoward : MonoBehaviour
{

    public float velocidad = 5f; // Velocidad de movimiento
    private float inputHorizontal; // Variable para almacenar la entrada horizontal
    public Rigidbody2D rb; // Referencia al Rigidbody2D del objeto
    private SpriteRenderer spriteRenderer; // Referencia al SpriteRenderer del objeto
    public float salto; // Fuerza del salto
    private bool saltoPulsado; // Guarda si se ha pulsado salto para aplicarlo en el FixedUpdate

    void Awake()
    {
        //en awake el acceso a los componentes propios, al ejecutarse antes que el start, para garantizar que se tengan los componentes propios antes de acceder a los de los hijos
        rb = GetComponent<Rigidbody2D>();

    }
    void Start()
    {
        //los componentes de los hijos se acceden en el start una vez que ya se tienen los propios
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        inputHorizontal = LeerMovimientoHorizontal();
    }

    void FixedUpdate()
    {
        //se hace aquí para que el movimiento sea más fluido y no dependa de los fps
        rb.linearVelocity = new Vector2(inputHorizontal * velocidad, rb.linearVelocity.y);

        if (saltoPulsado)
        {
            if (EstaEnElSuelo())
            {
                rb.AddForce(Vector2.up * salto, ForceMode2D.Impulse);
            }
            saltoPulsado = false;
        }
    }

    void LateUpdate()
    {
        //aquí hacemos el flip del sprite para que se vea más natural, ya que si lo hacemos en el FixedUpdate se vería raro
        if (inputHorizontal < 0)
        {
            spriteRenderer.flipX = true; // Voltear el sprite horizontalmente
        }
        else if (inputHorizontal > 0)
        {
            spriteRenderer.flipX = false; // Restaurar la orientación original del sprite
        }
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
            }
            else if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
            {
                direccion = 1f;
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                saltoPulsado = true;
            }
        }

        Gamepad gamepad = Gamepad.current;
        if (gamepad != null && gamepad.leftStick.ReadValue().x > 0.1f)
        {
            direccion = gamepad.leftStick.ReadValue().x;
        }

        return direccion;
    }

    bool EstaEnElSuelo()
    {
        //Con un raycast detectamos si el jugador está tocando el suelo
        Collider2D colliderPlayer = GetComponent<Collider2D>();
        Vector2 origen = new Vector2(colliderPlayer.bounds.center.x, colliderPlayer.bounds.min.y - 0.02f);
        RaycastHit2D hit = Physics2D.Raycast(origen, Vector2.down, 0.1f);

        if (hit.collider != null)
        {
            return true;
        }
        return false;
    }
}