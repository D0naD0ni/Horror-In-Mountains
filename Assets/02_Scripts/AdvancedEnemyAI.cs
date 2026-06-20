using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement; // NUEVO: Para poder reiniciar el nivel al morir

[RequireComponent(typeof(NavMeshAgent))]
public class AdvancedEnemyAI : MonoBehaviour
{
    [Header("Configuración de Patrulla")]
    public float patrolRadius = 30f;

    [Header("Configuración de Visión")]
    public float visionRange = 18f;
    public float visionAngle = 50f;
    public LayerMask obstacleMask;

    [Header("Mecánica de Teletransporte (Paranoia)")]
    public float timeBeforeTeleport = 120f; // Ajustado a 2 minutos
    public int teleportsBeforeAttack = 3; // Al 3er salto, cae cerca
    private int teleportCounter = 0;

    [Header("Modo Furia (Escape Final)")]
    public bool isEnraged = false; // El GameManager activa esto

    private Transform playerTransform;
    [HideInInspector] public NavMeshAgent agent; // Lo hacemos publico oculto para que el GameManager pueda subirle la velocidad
    private PlayerStatus playerStatus;
    private float teleportTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerStatus = playerObj.GetComponent<PlayerStatus>();
        }

        teleportTimer = timeBeforeTeleport;
        FindNewPatrolPoint();
    }

    void Update()
    {
        if (playerTransform == null) return;

        // 1. LÓGICA DE TELETRANSPORTE
        teleportTimer -= Time.deltaTime;
        if (teleportTimer <= 0f)
        {
            TeleportToNewArea();
            return;
        }

        // 2. LÓGICA DE PERSECUCIÓN
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        // NUEVO: Si está furioso (final del juego), ignora el escondite y va directo a matarte
        if (isEnraged)
        {
            agent.SetDestination(playerTransform.position);
        }
        else if (distanceToPlayer <= visionRange && CanSeePlayer(distanceToPlayer) && !playerStatus.isHiding)
        {
            // ESTADO: PERSECUCIÓN
            agent.SetDestination(playerTransform.position);
            teleportTimer = timeBeforeTeleport; // Reiniciamos el tiempo si te está persiguiendo
        }
        else
        {
            // ESTADO: DEAMBULAR / PATRULLAR
            if (playerStatus.isHiding && agent.hasPath && Vector3.Distance(agent.destination, playerTransform.position) < 2f)
            {
                agent.ResetPath();
            }

            if (!agent.hasPath || agent.remainingDistance < 1.5f)
            {
                FindNewPatrolPoint();
            }
        }
    }

    bool CanSeePlayer(float distanceToPlayer)
    {
        Vector3 directionToPlayer = (playerTransform.position - transform.position).normalized;
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

        if (angleToPlayer < visionAngle)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up, directionToPlayer, out hit, visionRange, ~obstacleMask))
            {
                if (hit.collider.CompareTag("Player"))
                {
                    return true;
                }
            }
        }
        return false;
    }

    void FindNewPatrolPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
        randomDirection += transform.position;
        NavMeshHit navHit;

        if (NavMesh.SamplePosition(randomDirection, out navHit, patrolRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(navHit.position);
        }
    }

    void TeleportToNewArea()
    {
        teleportCounter++;
        Vector3 targetPosition;

        // NUEVO: Lógica de paranoia vs ataque directo
        if (isEnraged || teleportCounter >= teleportsBeforeAttack)
        {
            Debug.Log("El monstruo salta CERCA del jugador.");
            targetPosition = playerTransform.position + Random.insideUnitSphere * 15f;
            teleportCounter = 0; // Reinicia el contador
        }
        else
        {
            Debug.Log("El monstruo salta LEJOS para generar paranoia.");
            Vector3 randomDirection = Random.insideUnitSphere.normalized;
            targetPosition = playerTransform.position + (randomDirection * Random.Range(30f, 60f));
        }

        NavMeshHit navHit;
        if (NavMesh.SamplePosition(targetPosition, out navHit, 20f, NavMesh.AllAreas)) // Radio ajustado para que no falle al buscar suelo
        {
            agent.Warp(navHit.position);
        }

        teleportTimer = timeBeforeTeleport;
    }

    // TU FUNCIÓN DE DIFICULTAD INTACTA
    public void IncreaseDifficulty()
    {
        agent.speed += 1.2f;
        visionRange += 3f;
        Debug.Log("¡La maldición aumenta! Nueva velocidad del monstruo: " + agent.speed);
    }

    // --- NUEVO: JUMPSCARE / GAME OVER ---
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Solo te atrapa si NO estás escondido (o si está en Modo Furia, donde el escondite ya no sirve)
            if (!playerStatus.isHiding || isEnraged)
            {
                Debug.Log("¡JUMPSCARE TRIGGERED! Game Over.");
                // Recarga la escena actual para volver a empezar
                SceneManager.LoadScene("GameOverScene");
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, visionRange);
    }
}