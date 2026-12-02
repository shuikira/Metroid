using UnityEngine;

public class GameDataControl : MonoBehaviour
{
    private int score;
    private bool hasWon;

    public int Score { get => score; set => score = value; }
    public bool HasWon { get => hasWon; set => hasWon = value; }

    private void Awake()
    {
        int numberInstances = FindObjectsOfType<GameDataControl>().Length;

        if (numberInstances != 1)
            Destroy(this.gameObject);
        else
            DontDestroyOnLoad(this.gameObject);
    }
}