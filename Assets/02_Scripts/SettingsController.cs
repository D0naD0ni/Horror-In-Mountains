using UnityEngine;

public class SettingsController : MonoBehaviour
{
    // Esta función la conectaremos al Slider
    public void SetGeneralVolume(float volume)
    {
        // AudioListener controla el volumen maestro de todo el juego en Unity
        AudioListener.volume = volume;
    }
}