using UnityEngine;
using UnityEngine.SceneManagement; // OBLIGATORIO para reiniciar niveles

public class EnemyAttack : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // Si el monstruo choca físicamente con el jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("¡El monstruo te atrapó! Reiniciando juego...");

            // Recargamos la escena activa actual
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }
    }
}
