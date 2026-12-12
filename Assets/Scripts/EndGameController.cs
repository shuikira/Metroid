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

        string mensajeFinal = gameData.HasWon ? "¡Conseguiste todos los powerups!" : "Vaya... Inténtalo de nuevo.";

        mensajeFinal += "\nPuntuación: " + gameData.Score;

        mensajeFinalTxt.text = mensajeFinal;
    }
}
