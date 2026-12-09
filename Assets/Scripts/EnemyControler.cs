using UnityEngine;

public class EnemyControler : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private GameDataControl gameData;
    private Vector3 posicionInicial, posicionDestino;
    public Vector3 posicionFinal;
    private bool moviendoAFin;

    void Start()
    {
        gameData = GameDataControl.Instance;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        posicionInicial = transform.position;
        moviendoAFin = true;
    }

    void Update()
    {
        posicionDestino = moviendoAFin ? posicionFinal : posicionInicial;
        transform.position = Vector3.MoveTowards(transform.position, posicionDestino, gameData.EnemySpeed * Time.deltaTime);

        if (transform.position == posicionFinal)
        {
            moviendoAFin = false;
        }
        else if (transform.position == posicionInicial)
        {
            moviendoAFin = true;
        }
    }

    void LateUpdate()
    {
        spriteRenderer.flipX = !moviendoAFin;
    }
}
