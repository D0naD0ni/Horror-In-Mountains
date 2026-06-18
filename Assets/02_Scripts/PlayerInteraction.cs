using UnityEngine;
using UnityEngine.UI; // Esto es obligatorio para controlar el componente Text

public class PlayerInteraction : MonoBehaviour
{
    [Header("Configuración del Raycast")]
    public float interactionDistance = 4f; // Distancia máxima para interactuar
    public LayerMask interactableLayer;    // Capa con la que va a chocar el Raycast

    [Header("Referencias de UI")]
    public Text uiPromptText; // Arrastraremos el texto acá

    private Camera mainCamera;

    void Start()
    {
        // Buscamos la cámara hija del jugador
        mainCamera = GetComponentInChildren<Camera>();

        // Nos aseguramos de que el texto empiece apagado
        if (uiPromptText != null)
        {
            uiPromptText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Creamos un rayo que sale desde el centro de la pantalla hacia adelante
        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        RaycastHit hit;

        // Lanzamos el Raycast físico
        if (Physics.Raycast(ray, out hit, interactionDistance, interactableLayer))
        {
            // Si chocamos con algo en la capa "Interactable", encendemos el texto
            if (uiPromptText != null)
            {
                uiPromptText.gameObject.SetActive(true);
            }

            // Si además el jugador presiona la tecla E...
            if (Input.GetKeyDown(KeyCode.E))
            {
                DestroyObject(hit.collider.gameObject);
            }
        }
        else
        {
            // Si no estamos mirando ningún objeto interactuable, apagamos el texto
            if (uiPromptText != null)
            {
                uiPromptText.gameObject.SetActive(false);
            }
        }
    }

    void DestroyObject(GameObject obj)
    {
        Debug.Log("Destruiste el objeto: " + obj.name);

        // Apagamos el texto de la UI inmediatamente para que no se quede colgado
        if (uiPromptText != null)
        {
            uiPromptText.gameObject.SetActive(false);
        }

        // Destruimos el talismán
        Destroy(obj);

        // NOTA PARA MAÑANA: Acá sumaremos un contador para activar el escape sequence final
    }
}