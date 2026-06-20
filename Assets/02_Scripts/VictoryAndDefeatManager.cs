using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryAndDefeatManager : MonoBehaviour
{
    // ESTO ES LO NUEVO: Apenas arranca esta pantalla, liberamos el mouse
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Función para el botón "Volver a Jugar"
    public void ReplayGame()
    {
        // Acordate de poner acá el nombre exacto de la escena de tu bosque
        SceneManager.LoadScene("GameScene");
    }

    // Función para el botón "Ir al Menú Principal"
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Función para el botón "Salir"
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
        // Si estás jugando desde el Editor de Unity, esto apaga el botón de Play
        UnityEditor.EditorApplication.isPlaying = false;
#else
            // Si el juego ya está compilado, esto cierra la aplicación de Windows
            Application.Quit();
#endif
    }
}
