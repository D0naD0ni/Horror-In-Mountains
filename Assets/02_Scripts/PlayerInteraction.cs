using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Configuración del Raycast")]
    public float interactionDistance = 4f;
    public LayerMask interactableLayer;

    [Header("Referencias de UI")]
    public Text uiPromptText;

    [Header("Efectos")]
    public GameObject explosionPrefab;

    private Camera mainCamera;
    private PlayerStatus playerStatus;
    private PlayerMovement playerMovement;

    private bool isCurrentlyHiding = false;
    private Vector3 positionBeforeHiding;

    void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        playerStatus = GetComponent<PlayerStatus>();
        playerMovement = GetComponent<PlayerMovement>();
        if (uiPromptText != null) uiPromptText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isCurrentlyHiding)
        {
            if (uiPromptText != null)
            {
                uiPromptText.gameObject.SetActive(true);
                uiPromptText.text = "Presiona [E] para salir del escondite";
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                ExitHiding();
            }
            return;
        }

        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance, interactableLayer))
        {
            if (uiPromptText != null) uiPromptText.gameObject.SetActive(true);

            // DETECTAR TALISMÁN
            if (hit.collider.name.Contains("Talisman"))
            {
                if (uiPromptText != null) uiPromptText.text = "Presiona [E] para destruir el talismán";

                if (Input.GetKeyDown(KeyCode.E))
                {
                    DestroyTalisman(hit.collider.gameObject);
                }
            }
            // DETECTAR ARBUSTO/ESCONDITE
            else if (hit.collider.GetComponent<HidingSpot>())
            {
                if (uiPromptText != null) uiPromptText.text = "Presiona [E] para esconderse";

                if (Input.GetKeyDown(KeyCode.E))
                {
                    Hide(hit.collider.GetComponent<HidingSpot>());
                }
            }
        }
        else
        {
            if (uiPromptText != null) uiPromptText.gameObject.SetActive(false);
        }
    }

    void DestroyTalisman(GameObject talisman)
    {
        if (explosionPrefab != null)
        {
            // Instanciamos las partículas exactamente donde estaba el cubo talismán
            Instantiate(explosionPrefab, talisman.transform.position, Quaternion.identity);
        }

        if (uiPromptText != null) uiPromptText.gameObject.SetActive(false);

        // --- LO NUEVO: LE AVISAMOS AL GAME MANAGER ---
        GameManager manager = Object.FindFirstObjectByType<GameManager>();
        if (manager != null)
        {
            manager.DestroyTalisman();
        }

        // Destruimos el objeto físico
        Destroy(talisman);
        Debug.Log("Talismán destruído.");

        // --- TU PROGRESIÓN ORIGINAL ---
        AdvancedEnemyAI enemyAI = Object.FindFirstObjectByType<AdvancedEnemyAI>();
        if (enemyAI != null)
        {
            enemyAI.IncreaseDifficulty();
        }
    }

    void Hide(HidingSpot spot)
    {
        isCurrentlyHiding = true;

        // 1. Guardamos dónde estábamos parados antes de escondernos
        positionBeforeHiding = transform.position;

        // 2. Calculamos la posición del arbusto pero MÁS ARRIBA para no caer al vacío
        Vector3 hidePosition = spot.transform.position;
        hidePosition.y += 1.5f; // <--- ESTA ES LA MAGIA: Te sube 1.5 metros

        // 3. Apagamos las físicas del jugador temporalmente para evitar bugs de colisión
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // 4. Movemos al jugador adentro del arbusto
        transform.position = hidePosition;

        // Le avisamos al sistema que estamos escondidos
        if (playerStatus != null) playerStatus.isHiding = true;
    }

    void ExitHiding()
    {
        isCurrentlyHiding = false;

        // 1. Volvemos exactamente a la posición donde estábamos antes de escondernos
        transform.position = positionBeforeHiding;

        // 2. Prendemos las físicas de nuevo
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = true;

        // Le avisamos al sistema que salimos del escondite
        if (playerStatus != null) playerStatus.isHiding = false;

        // Limpiamos el texto de la pantalla
        if (uiPromptText != null) uiPromptText.gameObject.SetActive(false);
    }
}