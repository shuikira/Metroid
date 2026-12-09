using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI livesTxt;
    public TextMeshProUGUI scoreTxt;
    public TextMeshProUGUI timeTxt;
    public TextMeshProUGUI powerUpsTxt;

    private GameDataControl gameData;

    void Start()
    {
        gameData = GameDataControl.Instance;
    }

    void Update()
    {
        if (gameData == null) return;

        livesTxt.text = "VIDAS: " + gameData.Lives;
        scoreTxt.text = "PUNTOS: " + gameData.Score;
        timeTxt.text = "TIEMPO: " + Mathf.CeilToInt(gameData.TimeLeft);
        powerUpsTxt.text = "POWER UPS: " + gameData.CollectedPowerUps + "/" + gameData.TotalPowerUps;
    }
}
