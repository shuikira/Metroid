using UnityEngine;

public class EnemyControler : MonoBehaviour
{

    private SpriteRenderer spriteRenderer; // Referencia al SpriteRenderer del objeto
    private Vector3 posicionInicial, posicionDestino; // Posición inicial del enemigo
    public Vector3 posicionFinal;  // Posición final del enemigo
    public float velocidad = 2f; // Velocidad de movimiento del enemigo
    private bool moviendoAFin; // Indica si el enemigo se está moviendo hacia el final del camino
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        posicionInicial = transform.position; //Posición inicial del enemigo
        moviendoAFin = true; // Comenzar moviéndose hacia el final del camino
    }

    // Update is called once per frame
    void Update()
    {
        posicionDestino = moviendoAFin ? posicionFinal : posicionInicial; // Determinar la posición de destino según la dirección del movimiento
        transform.position = Vector3.MoveTowards(transform.position, posicionDestino, velocidad * Time.deltaTime);
        if (transform.position == posicionFinal)
        {
            moviendoAFin = false; // Cambiar la dirección del movimiento al llegar a la posición de destino
        } else if (transform.position == posicionInicial)
        {
            moviendoAFin = true; // Cambiar la dirección del movimiento al llegar a la posición de destino
        }
    }

    void LateUpdate()
    {
        //aquí hacemos el flip del sprite para que se vea más natural, ya que si lo hacemos en el FixedUpdate se vería raro
        if (moviendoAFin)
        {
            spriteRenderer.flipX = false; // Restaurar la orientación original del sprite
        }
        else
        {
            spriteRenderer.flipX = true; // Voltear el sprite horizontalmente
        }
    }
}
