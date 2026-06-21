using UnityEngine;

public class AmbientAudio : MonoBehaviour
{
    [Header("Fuentes de Audio")]
    public AudioSource ambientLoopSource; 
    public AudioSource randomTensionSource; 

    [Header("Tensión Aleatoria")]
    public AudioClip[] tensionClips; 
    public float minWaitTime = 15f; // Tiempo mínimo entre sonidos
    public float maxWaitTime = 40f; // Tiempo máximo entre sonidos

    private float timer;

    void Start()
    {
        timer = Random.Range(minWaitTime, maxWaitTime);
    }

    void Update()
    {
        // Cuenta regresiva para el próximo susto aleatorio
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Playrandomtension();
            timer = Random.Range(minWaitTime, maxWaitTime); // Reinicia el reloj
        }
    }

    void Playrandomtension()
    {
        if (tensionClips.Length > 0)
        {
            // Elige un sonido al azar de la lista y lo reproduce
            int index = Random.Range(0, tensionClips.Length);
            randomTensionSource.PlayOneShot(tensionClips[index]);
        }
    }
}