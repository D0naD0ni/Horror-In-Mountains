using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float speed = 5f;
    public float gravity = -9.81f;

    [Header("Configuración de Cámara")]
    public Transform cameraPivot; // ¡VITAL! Acá va tu objeto CameraPivot
    public float mouseSensitivity = 200f;
    private float xRotation = 0f;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Bloqueamos y ocultamos el mouse en el centro de la pantalla
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. --- MIRAR CON EL MOUSE (Siempre activo, incluso en el arbusto) ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Para no romperte el cuello hacia atrás

        if (cameraPivot != null)
        {
            cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // Mirar arriba/abajo
        }
        transform.Rotate(Vector3.up * mouseX); // Girar el cuerpo izquierda/derecha

        // 2. --- MOVER CON WASD Y GRAVEDAD (Con protección para el arbusto) ---
        // Solo nos movemos y calculamos gravedad si el controlador no fue apagado por el arbusto
        if (controller != null && controller.enabled)
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");

            Vector3 move = transform.right * x + transform.forward * z;
            controller.Move(move * speed * Time.deltaTime);

            // Gravedad
            if (!controller.isGrounded)
            {
                velocity.y += gravity * Time.deltaTime;
            }
            else if (velocity.y < 0)
            {
                velocity.y = -2f; // Mantiene al jugador pegado al suelo
            }

            controller.Move(velocity * Time.deltaTime);
        }
    }
}