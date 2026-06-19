using UnityEngine;
using UnityEngine.SceneManagement; // OBLIGATORIO para cambiar de escenas

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        // Carga la escena número 1 en la cola (tu bosque)
        SceneManager.LoadScene(1);
    }

    public void OpenSettings()
    {
        // Más adelante conectaremos esto a un panel visual de ajustes
        Debug.Log("Abriendo menú de ajustes...");
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); // Nota: Esto solo cierra el juego cuando ya está exportado (Build)
    }
}
