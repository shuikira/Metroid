using UnityEngine;
using TMPro;

public class EndGameController : MonoBehaviour
{
    public TextMeshProUGUI mensajeFinalTxt;

    void Start()
    {
        GameDataControl gameData = GameDataControl.Instance;

        // Si se abre EndLevel directamente sin pasar por el nivel
        if (gameData == null)
        {
            mensajeFinalTxt.text = "";
            return;
        }

        string mensajeFinal = gameData.HasWon ? "HAS GANADO!!!" : "UPS...HAS PERDIDO";

        if (gameData.HasWon)
            mensajeFinal += " PUNTUACIÓN: " + gameData.Score;

        mensajeFinalTxt.text = mensajeFinal;
    }
}
