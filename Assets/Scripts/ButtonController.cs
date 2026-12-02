using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonController : MonoBehaviour
{
    public void OnPlayButton()
    {
        // Escena que se carga al pulsar Jugar
        SceneManager.LoadScene("Level1");
    }

    public void OnMenuButton()
    {
        // Escena que se carga al pulsar Menú (en Créditos y FinNivel)
        SceneManager.LoadScene("Menu");
    }

    public void OnCreditsButton()
    {
        // Escena que se carga al pulsar Créditos en el menú principal
        SceneManager.LoadScene("Credits");
    }

    public void OnExitButton()
    {
        // Ejecución para el botón SALIR
        Application.Quit();
    }
}