using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float walkSpeed = 4.5f;
    public float mouseSensitivity = 2f;

    private Rigidbody rb;
    private Camera playerCamera;
    private float verticalLookRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();

        // Ocultamos y bloqueamos el cursor del mouse en el centro
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // ROTACIÓN DE LA CÁMARA (Mirar alrededor con el Mouse)
        transform.Rotate(Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity);

        verticalLookRotation -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -85f, 85f); // Limita para no mirar dentro de tu propio cuerpo
        playerCamera.transform.localEulerAngles = Vector3.right * verticalLookRotation;
    }

    void FixedUpdate()
    {
        // MOVIMIENTO FÍSICO (Caminar con WASD)
        float moveHorizontal = Input.GetAxisRaw("Horizontal");
        float moveVertical = Input.GetAxisRaw("Vertical");

        // Calculamos hacia dónde queremos ir basándonos en dónde estamos mirando
        Vector3 moveDirection = (transform.forward * moveVertical + transform.right * moveHorizontal).normalized;

        // Aplicamos la velocidad al Rigidbody, manteniendo la velocidad de caída (gravedad)
        Vector3 targetVelocity = moveDirection * walkSpeed;
        targetVelocity.y = rb.linearVelocity.y;

        rb.linearVelocity = targetVelocity;
    }
}
