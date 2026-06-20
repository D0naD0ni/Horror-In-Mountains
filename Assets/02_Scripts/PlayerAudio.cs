using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Configuración de Pasos")]
    public AudioSource footstepSource; // Arrastra un AudioSource acá

    void Update()
    {
        // Detectamos si el jugador está tocando WASD o las flechas
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Si se está moviendo y el sonido NO está sonando, lo reproducimos
        if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
        {
            if (!footstepSource.isPlaying)
            {
                footstepSource.Play();
            }
        }
        else // Si está quieto, lo frenamos
        {
            if (footstepSource.isPlaying)
            {
                footstepSource.Pause();
            }
        }
    }
}