using UnityEngine;

public class AmbientAudio : MonoBehaviour
{
    [Header("Fuentes de Audio")]
    public AudioSource ambientLoopSource; // El viento constante
    public AudioSource randomTensionSource; // El que tira los sonidos de miedo

    [Header("Tensión Aleatoria")]
    public AudioClip[] tensionClips; // Podés poner 1 o varios sonidos acá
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