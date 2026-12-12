using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonController : MonoBehaviour
{
    [SerializeField] private GameObject nextLevelButton;

    void Start()
    {
        if (nextLevelButton != null)
        {
            //solo se muestra si has ganado y hay un nivel siguiente
            nextLevelButton.SetActive(!string.IsNullOrEmpty(PlayerController.NextLevel));
        }
    }

    public void OnPlayButton()
    {
        //escena que se carga al pulsar Jugar
        SceneManager.LoadScene("Level1");
    }

    public void OnNextLevelButton()
    {
        //escena que se carga al pulsar siguiente nivel (en EndLevel)
        SceneManager.LoadScene(PlayerController.NextLevel);
    }

    public void OnMenuButton()
    {
        //escena que se carga al pulsar menú (en créditos y FinNivel)
        SceneManager.LoadScene("Menu");
    }

    public void OnCreditsButton()
    {
        //escena que se carga al pulsar créditos en el menú principal
        SceneManager.LoadScene("Credits");
    }

    public void OnExitButton()
    {
        //ejecución para el botón salir
        Application.Quit();
    }
}
