using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.AI; // Para poder modificar al NavMeshAgent directamente

public class GameManager : MonoBehaviour
{
    [Header("Objetivos y Dificultad")]
    public int talismanesRestantes = 5;
    private int talismanesTotales; // Para saber cuántos había al inicio

    [Header("Velocidad del Monstruo")]
    public NavMeshAgent agenteMonstruo; // Arrastra el NavMeshAgent de tu monstruo aquí
    public float velocidadMinima = 3.5f; // Velocidad al inicio (lento)
    public float velocidadMaxima = 7.5f; // Velocidad con 1 talismán (rápido pero justo)

    [Header("Secuencia Final")]
    public bool modoSupervivencia = false;
    public float tiempoSupervivencia = 60f;
    public TextMeshProUGUI uiText;

    void Start()
    {
        // Guardamos cuántos talismanes pusiste en el mapa al arrancar
        talismanesTotales = talismanesRestantes;

        if (agenteMonstruo != null)
            agenteMonstruo.speed = velocidadMinima;
    }

    void Update()
    {
        if (!modoSupervivencia)
        {
            uiText.text = "Talismanes: " + talismanesRestantes + " / " + talismanesTotales;
        }
        else
        {
            // Lógica del Asalto Final
            tiempoSupervivencia -= Time.deltaTime;
            uiText.text = "¡SOBREVIVE!: " + Mathf.Ceil(tiempoSupervivencia).ToString();
            uiText.color = Color.red;

            if (tiempoSupervivencia <= 0)
            {
                Debug.Log("¡VICTORIA!");
                SceneManager.LoadScene("VictoryScene"); ;
            }
        }
    }

    // Tu script del Talismán debe llamar a esta función
    public void DestroyTalisman()
    {
        talismanesRestantes--;

        // MATEMÁTICA PRO: Calcula el porcentaje de avance (de 0.0 a 1.0)
        float porcentajeCompletado = 1.0f - ((float)talismanesRestantes / talismanesTotales);

        // Sube la velocidad del monstruo proporcionalmente sin pasarse del límite
        if (agenteMonstruo != null)
        {
            agenteMonstruo.speed = Mathf.Lerp(velocidadMinima, velocidadMaxima, porcentajeCompletado);
        }

        if (talismanesRestantes <= 0 && !modoSupervivencia)
        {
            InitiateEscape();
        }
    }

    void InitiateEscape()
    {
        modoSupervivencia = true;
        // En el asalto final, le damos un boost extra para que sea letal
        if (agenteMonstruo != null)
            agenteMonstruo.speed = velocidadMaxima + 1.5f;
    }
}