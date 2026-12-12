using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI livesTxt;
    public TextMeshProUGUI scoreTxt;
    public TextMeshProUGUI timeTxt;
    public TextMeshProUGUI powerUpsTxt;
    [SerializeField] private bool mostrarEtiquetas = true;

    private GameDataControl gameData;

    void Start()
    {
        gameData = GameDataControl.Instance;
    }

    void Update()
    {
        if (gameData == null) return;

        livesTxt.text = (mostrarEtiquetas ? "VIDAS: " : "") + gameData.Lives;
        scoreTxt.text = (mostrarEtiquetas ? "PUNTOS: " : "") + gameData.Score;
        timeTxt.text = (mostrarEtiquetas ? "TIEMPO: " : "") + Mathf.CeilToInt(gameData.TimeLeft);
        powerUpsTxt.text = (mostrarEtiquetas ? "POWER UPS: " : "") + gameData.CollectedPowerUps + "/" + gameData.TotalPowerUps;
    }
}
