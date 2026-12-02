using UnityEngine;
using TMPro;

public class EndGameController : MonoBehaviour
{
    private GameDataControl gameData;
    public TextMeshProUGUI mensajeFinalTxt;

    void Start()
    {
        gameData = GameObject.Find("GameDataControl").GetComponent<GameDataControl>();

        // Mensaje según si ha ganado o perdido
        string mensajeFinal = gameData.HasWon ? "HAS GANADO!!!" : "UPS...HAS PERDIDO";

        // Si ha ganado, añade la puntuación
        if (gameData.HasWon)
            mensajeFinal += " PUNTUACIÓN: " + gameData.Score;

        // Asigna el texto al objeto en pantalla
        mensajeFinalTxt.text = mensajeFinal;
    }
}