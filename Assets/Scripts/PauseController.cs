using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    // Panel que se muestra en pausa (desactivado por defecto)
    [SerializeField] private GameObject pausePanel;

    private bool paused;

    void Start()
    {
        SetPaused(false);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            SetPaused(!paused);
        }
    }

    private void SetPaused(bool value)
    {
        paused = value;
        Time.timeScale = paused ? 0f : 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(paused);
        }
    }

    // Botón Continuar
    public void OnResumeButton()
    {
        SetPaused(false);
    }

    // Botón Menú (desde la pausa)
    public void OnMenuButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    // Por seguridad: si se sale de la escena estando en pausa, el tiempo vuelve a correr
    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
