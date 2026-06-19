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
        Destroy(talisman);
        Debug.Log("Talismán destruído.");

        // PROGRESIÓN (Warning amarillo solucionado usando FindFirstObjectByType)
        AdvancedEnemyAI enemyAI = Object.FindFirstObjectByType<AdvancedEnemyAI>();
        if (enemyAI != null)
        {
            enemyAI.IncreaseDifficulty();
        }
    }

    void Hide(HidingSpot hidingSpot)
    {
        isCurrentlyHiding = true;
        playerStatus.isHiding = true;
        positionBeforeHiding = transform.position;

        // FRENAR LA INERCIA FÍSICA EN SECO
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (hidingSpot.hidePosition != null)
            transform.position = hidingSpot.hidePosition.position;
        else
            transform.position = hidingSpot.transform.position;

        if (playerMovement != null) playerMovement.canMove = false;
    }

    void ExitHiding()
    {
        isCurrentlyHiding = false;
        playerStatus.isHiding = false;

        transform.position = positionBeforeHiding;

        if (playerMovement != null) playerMovement.canMove = true;
        if (uiPromptText != null) uiPromptText.gameObject.SetActive(false);
    }
}