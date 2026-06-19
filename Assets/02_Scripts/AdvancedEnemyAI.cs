using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AdvancedEnemyAI : MonoBehaviour
{
    [Header("Configuración de Patrulla")]
    public float patrolRadius = 30f;

    [Header("Configuración de Visión")]
    public float visionRange = 18f;
    public float visionAngle = 50f;
    public LayerMask obstacleMask;

    [Header("Mecánica de Teletransporte")]
    public float timeBeforeTeleport = 25f;

    private Transform playerTransform;
    private NavMeshAgent agent;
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

        teleportTimer -= Time.deltaTime;
        if (teleportTimer <= 0f)
        {
            TeleportToNewArea();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= visionRange && CanSeePlayer(distanceToPlayer) && !playerStatus.isHiding)
        {
            // ESTADO: PERSECUCIÓN
            agent.SetDestination(playerTransform.position);
            teleportTimer = timeBeforeTeleport;
        }
        else
        {
            // ESTADO: DEAMBULAR / PATRULLAR
            // NUEVO: Si nos venía persiguiendo pero el jugador se acaba de esconder, borramos su destino
            if (playerStatus.isHiding && agent.hasPath && Vector3.Distance(agent.destination, playerTransform.position) < 2f)
            {
                agent.ResetPath(); // Frena al monstruo en seco para que no atraviese el arbusto
            }

            if (!agent.hasPath || agent.remainingDistance < 1.5f)
            {
                FindNewPatrolPoint(); // Busca una nueva ruta lejos de ahí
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
        Debug.Log("El monstruo se aburrió y se teletransportó a otra zona del mapa.");

        Vector3 randomPosition = Random.insideUnitSphere * 50f;
        randomPosition += playerTransform.position;

        NavMeshHit navHit;
        if (NavMesh.SamplePosition(randomPosition, out navHit, 50f, NavMesh.AllAreas))
        {
            agent.Warp(navHit.position);
        }

        teleportTimer = timeBeforeTeleport;
    }

    // AQUÍ ADENTRO ESTÁ LA FUNCIÓN, COMO DEBE SER
    public void IncreaseDifficulty()
    {
        agent.speed += 1.2f;
        visionRange += 3f;
        Debug.Log("¡La maldición aumenta! Nueva velocidad del monstruo: " + agent.speed);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, visionRange);
    }
}