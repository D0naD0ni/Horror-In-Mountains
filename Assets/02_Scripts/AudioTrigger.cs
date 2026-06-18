using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioTrigger : MonoBehaviour
{
    private AudioSource audioSource;
    private bool yaSono = false; // Para asegurarnos de que el susto ocurra solo una vez

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Si el objeto que entra al trigger tiene el Tag "Player" y el sonido no sonó aún...
        if (other.CompareTag("Player") && !yaSono)
        {
            audioSource.Play(); // Reproduce el sonido
            yaSono = true;      // Bloquea el trigger para que no vuelva a sonar
            Debug.Log("¡Susto activado!");
        }
    }
}