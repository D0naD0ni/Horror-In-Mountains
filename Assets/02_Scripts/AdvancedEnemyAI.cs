using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using System.Collections;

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
    public float timeBeforeTeleport = 120f;
    public int teleportsBeforeAttack = 4;
    private int teleportCounter = 0;

    [Header("Modo Furia (Escape Final)")]
    public bool isEnraged = false;

    [Header("Audio del Monstruo")]
    public AudioSource footstepSource;
    public AudioSource sfxSource;
    public AudioSource musicSource;
    public AudioClip sfxGrito;

    private Transform playerTransform;
    [HideInInspector] public NavMeshAgent agent;
    private PlayerStatus playerStatus;
    private float teleportTimer;

    private bool isChasing = false;
    private bool isJumpscareActive = false;

    private float chaseMemoryTimer = 0f;
    private float chaseMemoryDuration = 3f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Buscamos al jugador por su Tag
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
        if (playerTransform == null || isJumpscareActive) return;

        HandleMonsterFootsteps();

        teleportTimer -= Time.deltaTime;
        if (teleportTimer <= 0f)
        {
            TeleportToNewArea();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        bool canSeeNow = (distanceToPlayer <= visionRange && CanSeePlayer(distanceToPlayer) && !playerStatus.isHiding);

        bool shouldChase = isEnraged || canSeeNow;

        if (shouldChase)
        {
            chaseMemoryTimer = chaseMemoryDuration;

            if (!isChasing)
            {
                isChasing = true;
                if (sfxSource != null && sfxGrito != null && !sfxSource.isPlaying)
                {
                    sfxSource.PlayOneShot(sfxGrito);
                }
                if (musicSource != null && !musicSource.isPlaying)
                {
                    musicSource.Play();
                }
            }

            agent.SetDestination(playerTransform.position);
            teleportTimer = timeBeforeTeleport;
        }
        else
        {
            if (isChasing)
            {
                chaseMemoryTimer -= Time.deltaTime;
                if (chaseMemoryTimer <= 0f)
                {
                    isChasing = false;
                    if (musicSource != null) musicSource.Stop();
                }
            }
            else
            {
                if (playerStatus != null && playerStatus.isHiding && agent.hasPath && Vector3.Distance(agent.destination, playerTransform.position) < 2f)
                {
                    agent.ResetPath();
                }

                if (!agent.hasPath || agent.remainingDistance < 1.5f)
                {
                    FindNewPatrolPoint();
                }
            }
        }
    }

    void HandleMonsterFootsteps()
    {
        if (footstepSource == null) return;

        if (agent.velocity.magnitude > 0.1f)
        {
            if (!footstepSource.isPlaying) footstepSource.Play();
        }
        else
        {
            if (footstepSource.isPlaying) footstepSource.Pause();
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

        if (isEnraged || teleportCounter >= teleportsBeforeAttack)
        {
            Vector3 randomDirection = Random.insideUnitSphere.normalized;
            targetPosition = playerTransform.position + (randomDirection * Random.Range(20f, 30f));
            teleportCounter = 0;
        }
        else
        {
            Vector3 randomDirection = Random.insideUnitSphere.normalized;
            targetPosition = playerTransform.position + (randomDirection * Random.Range(40f, 80f));
        }

        NavMeshHit navHit;
        if (NavMesh.SamplePosition(targetPosition, out navHit, 20f, NavMesh.AllAreas))
        {
            agent.Warp(navHit.position);
        }

        teleportTimer = timeBeforeTeleport;
    }

    public void IncreaseDifficulty()
    {
        agent.speed += 1.2f;
        visionRange += 3f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isJumpscareActive)
        {
            if (playerStatus == null || !playerStatus.isHiding || isEnraged)
            {
                StartCoroutine(JumpscareRoutine());
            }
        }
    }

    // --- SECUENCIA DE JUMPSCARE MEJORADA ---
    IEnumerator JumpscareRoutine()
    {
        isJumpscareActive = true;

        // 1. Frenamos por completo al monstruo en el terreno
        agent.isStopped = true;
        agent.velocity = Vector3.zero;

        if (musicSource != null) musicSource.Stop();
        if (footstepSource != null) footstepSource.Stop();

        // 2. Congelamos scripts y físicas del jugador para evitar empujones
        PlayerMovement mov = null;
        if (playerStatus != null)
        {
            mov = playerStatus.GetComponent<PlayerMovement>();
            if (mov != null) mov.enabled = false;

            CharacterController cc = playerStatus.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
        }

        // 3. Disparar animación (Por las dudas, intentamos los dos nombres posibles)
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.SetTrigger("Attack");
            anim.SetTrigger("Ataque");
        }

        if (sfxSource != null && sfxGrito != null)
        {
            sfxSource.PlayOneShot(sfxGrito);
        }

        // 4. NUEVO ENFOQUE: Rotamos el cuerpo y el pivote del jugador directamente hacia el monstruo
        if (playerTransform != null)
        {
            // Girar el cuerpo horizontalmente hacia el monstruo
            Vector3 dirHorizontal = transform.position - playerTransform.position;
            dirHorizontal.y = 0; // Evitamos inclinaciones raras en el cuerpo
            if (dirHorizontal != Vector3.zero)
            {
                playerTransform.rotation = Quaternion.LookRotation(dirHorizontal);
            }

            // Girar el CameraPivot verticalmente hacia la cara del monstruo
            if (mov != null && mov.cameraPivot != null)
            {
                Vector3 caraDelMonstruo = transform.position + (Vector3.up * 3f); // Altura de los ojos
                Vector3 dirVertical = caraDelMonstruo - mov.cameraPivot.position;

                if (dirVertical != Vector3.zero)
                {
                    mov.cameraPivot.rotation = Quaternion.LookRotation(dirVertical);
                }
            }
        }

        // Esperamos a que se ejecute el susto en pantalla
        yield return new WaitForSeconds(1.5f);

        // Volvemos a activar el cursor y cargamos la escena de perder
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("GameOverScene");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, visionRange);
    }
}