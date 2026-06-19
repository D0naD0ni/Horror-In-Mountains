using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float walkSpeed = 4.5f;
    public float mouseSensitivity = 2f;

    [Header("Cámara (Arrastrar aquí el CameraPivot)")]
    public Transform cameraPivot; // Apuntamos al pivote intermedio, no a Cinemachine directamente

    private Rigidbody rb;
    private float verticalLookRotation;
    public bool canMove = true; // Controla si podemos caminar

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Gira el cuerpo entero del jugador hacia los lados
        transform.Rotate(Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity);

        // Calcula la rotación de la cabeza hacia arriba y abajo
        verticalLookRotation -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -85f, 85f);

        // Aplicamos la rotación vertical al pivote de la cámara
        if (cameraPivot != null)
        {
            // Usamos Quaternion.Euler, que es el estándar más seguro para rotaciones y no choca con Cinemachine
            cameraPivot.localRotation = Quaternion.Euler(verticalLookRotation, 0f, 0f);
        }
        else
        {
            // Si te olvidaste de arrastrar el pivote en el Inspector, la consola te lo avisará en rojo
            Debug.LogError("⚠️ FALTA ASIGNAR: Arrastra el objeto 'CameraPivot' al script PlayerMovement en el Inspector.");
        }
    }

    void FixedUpdate()
    {
        if (!canMove)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0); // Frena en seco pero mantiene la gravedad
            return;
        }

        float moveHorizontal = Input.GetAxisRaw("Horizontal");
        float moveVertical = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = (transform.forward * moveVertical + transform.right * moveHorizontal).normalized;

        Vector3 targetVelocity = moveDirection * walkSpeed;
        targetVelocity.y = rb.linearVelocity.y;

        rb.linearVelocity = targetVelocity;

    }
}