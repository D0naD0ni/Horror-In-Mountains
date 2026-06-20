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
    private Vector3 targetHidePosition; // NUEVO: Guarda la posicion fija del arbusto
    private HidingSpot currentHidingSpot;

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
            // --- LA MAGIA ACÁ ---
            // Clavamos tu posición para que la pendiente no te mueva, 
            // pero como NO apagamos el script, la cámara se puede mover libremente.
            transform.position = targetHidePosition;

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
            Instantiate(explosionPrefab, talisman.transform.position, Quaternion.identity);
        }

        if (uiPromptText != null) uiPromptText.gameObject.SetActive(false);

        GameManager manager = Object.FindFirstObjectByType<GameManager>();
        if (manager != null)
        {
            manager.DestroyTalisman();
        }

        Destroy(talisman);
        Debug.Log("Talismán destruído.");

        AdvancedEnemyAI enemyAI = Object.FindFirstObjectByType<AdvancedEnemyAI>();
        if (enemyAI != null)
        {
            enemyAI.IncreaseDifficulty();
        }
    }

    void Hide(HidingSpot spot)
    {
        isCurrentlyHiding = true;
        currentHidingSpot = spot;
        positionBeforeHiding = transform.position;

        Vector3 hidePosition = spot.transform.position;
        hidePosition.y += 1.0f; // Ajuste de altura para no caer al vacío
        targetHidePosition = hidePosition; // Guardamos la posición en la memoria

        // Desactivamos colisiones para evitar tirones físicos
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // YA NO APAGAMOS EL SCRIPT DE MOVIMIENTO (Así la cámara sigue viva)

        // Volvemos invisible el arbusto para el jugador
        Renderer[] renderers = spot.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }

        transform.position = hidePosition;
        if (playerStatus != null) playerStatus.isHiding = true;
    }

    void ExitHiding()
    {
        isCurrentlyHiding = false;

        transform.position = positionBeforeHiding;

        // Reactivamos las físicas normales
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = false;

        // Volvemos a mostrar el arbusto en el mapa
        if (currentHidingSpot != null)
        {
            Renderer[] renderers = currentHidingSpot.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                r.enabled = true;
            }
            currentHidingSpot = null;
        }

        if (playerStatus != null) playerStatus.isHiding = false;
        if (uiPromptText != null) uiPromptText.gameObject.SetActive(false);
    }
}