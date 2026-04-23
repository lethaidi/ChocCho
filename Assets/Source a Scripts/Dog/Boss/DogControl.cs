using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class DogControl : MonoBehaviour
{
    [Header("AI Settings")]
    public float detectionRadius = 10f;
    public float chaseSpeed = 4f;
    public float patrolSpeed = 2f;
    public float patrolRadius = 8f;
    public float waitTime = 2f;

    private Vector3 startPos;
    private Quaternion startRot;

    [Header("Detection Hysteresis")]
    public float detectionBuffer = 0.5f;
    public float detectionDebounceTime = 0.15f;
    public bool isPlayerInDetection = false;
    private float detectionStateTimer = 0f;

    [Header("Attack Settings")]
    public float attackCooldown = 2f;
    public float attackRange = 1.5f;

    [Header("Hunt Settings")]
    public float huntCooldown = 10f;
    public bool canHunt = true;
    private Vector3 huntTarget = Vector3.zero;

    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;
    public PlayerHide playerHide;

    private float waitTimer = 0f;

    [Header("Spawn List Ally")]
    public GameObject[] allyPrefabs;
    public GameObject spawnSpot;
    public bool canSpawn = false;

    [Header("Feed Dog")]
    public FeedDog feedDogScript;
    public GameObject feedPanel;

    private Coroutine attackCoroutine;

    [Header("Animation")]
    public Animator dogAnimator;
    public bool isReachPlayer = false;

    private enum DogState { Idle, Walk, Run, Attack }
    private DogState currentState = DogState.Idle;


    // --------------------------- //
    // UNITY METHODS
    // --------------------------- //
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        playerHide = FindObjectOfType<PlayerHide>();
    }

    private void Start()
    {
        CamManager button = FindObjectOfType<CamManager>();
        if (button != null && !button.isPlay) return;

        Vector3 firstPos = RandomNavmeshLocation(patrolRadius);
        agent.speed = patrolSpeed;
        agent.SetDestination(firstPos);

        startPos = transform.position;
        startRot = transform.rotation;

        UpdateAnimationState(DogState.Walk);

        // Spawn ally loop
        if (canSpawn) StartCoroutine(SpawnAllyLoop(10f));
    }

    private void Update()
    {
        if (!CheckPlayerReference()) return;
        if (!CheckGameState()) return;

        float distance = Vector3.Distance(transform.position, player.position);
        UpdateDetection(distance);

        if (isPlayerInDetection) HandleChaseAndAttack(distance);
        else HandleHuntOrPatrol();
    }


    // --------------------------- //
    // SPAWN
    // --------------------------- //
    public IEnumerator SpawnAllyLoop(float delay)
    {
        if (!canSpawn) yield break;

        while (true)
        {
            yield return new WaitForSeconds(delay);

            if (spawnSpot != null && allyPrefabs.Length > 0)
            {
                int index = Random.Range(0, allyPrefabs.Length);
                Instantiate(allyPrefabs[index], spawnSpot.transform.position, Quaternion.identity);
            }
        }
    }


    // --------------------------- //
    // CHECK & DETECTION
    // --------------------------- //
    private bool CheckPlayerReference()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (player == null)
        {
            Patrol();
            return false;
        }

        return true;
    }

    private bool CheckGameState()
    {
        CamManager button = FindObjectOfType<CamManager>();

        if (button != null && !button.isPlay)
        {
            agent.isStopped = true;
            UpdateAnimationState(DogState.Idle);
            return false;
        }
        else
        {
            agent.isStopped = false;
            return true;
        }
    }

    private void UpdateDetection(float distance)
    {
        bool desiredDetection = isPlayerInDetection;

        if (!isPlayerInDetection && distance <= detectionRadius)
            desiredDetection = true;
        else if (isPlayerInDetection && distance > detectionRadius + detectionBuffer)
            desiredDetection = false;

        if (desiredDetection != isPlayerInDetection)
        {
            detectionStateTimer += Time.deltaTime;
            if (detectionStateTimer >= detectionDebounceTime)
            {
                isPlayerInDetection = desiredDetection;
                detectionStateTimer = 0f;
            }
        }
        else
        {
            detectionStateTimer = 0f;
        }
    }


    // --------------------------- //
    // BEHAVIOUR HANDLERS
    // --------------------------- //
    private void HandleChaseAndAttack(float distance)
    {
        if (playerHide == null || !playerHide.IsHiding())
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);

            if (!isReachPlayer) UpdateAnimationState(DogState.Run);
        }
        else
        {
            Patrol();
            return;
        }

        HandleAttack(distance);
    }

    private bool HandleFeed(float distance)
    {
        if (feedDogScript == null) return false;

        if (distance <= 1f && (playerHide == null || !playerHide.IsHiding()))
        {
            CountBoneItem countBoneItem = FindObjectOfType<CountBoneItem>();

            if (countBoneItem == null || !countBoneItem.isHoldItem || countBoneItem.count == 0)
            {
                if (feedPanel != null) feedPanel.SetActive(false);

                agent.speed = chaseSpeed;
                feedDogScript.DisAppearedFeedIcon();

                return false;
            }
            else
            {
                if (feedPanel != null) feedPanel.SetActive(true);

                agent.isStopped = true;
                feedDogScript.AppearFeedIcon();
                UpdateAnimationState(DogState.Idle);

                return true; // Ngăn attack
            }
        }
        else
        {
            if (feedPanel != null) feedPanel.SetActive(false);
            feedDogScript.DisAppearedFeedIcon();
            return false;
        }
    }

    private void HandleAttack(float distance)
    {
        if (HandleFeed(distance)) return;

        if (distance <= attackRange && (playerHide == null || !playerHide.IsHiding()))
        {
            agent.isStopped = true;
            isReachPlayer = true;
            UpdateAnimationState(DogState.Attack);

            if (attackCoroutine == null)
                attackCoroutine = StartCoroutine(AttackPlayer());
        }
        else if (isReachPlayer)
        {
            StopAttack();
        }
    }

    private void HandleHuntOrPatrol()
    {
        if (huntTarget != Vector3.zero && !isReachPlayer)
        {
            UpdateAnimationState(DogState.Run);

            if (Vector3.Distance(transform.position, huntTarget) < 1f)
            {
                huntTarget = Vector3.zero;
                agent.SetDestination(startPos);

                canHunt = false;
                StartCoroutine(ResetHuntCooldown());
            }
        }
        else
        {
            if (canHunt) HuntPlayer();
            else Patrol();
        }
    }


    // --------------------------- //
    // PATROL & HUNT
    // --------------------------- //
    private void Patrol()
    {
        agent.speed = patrolSpeed;

        if (!agent.hasPath || agent.remainingDistance < 0.5f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                Vector3 randomPos = RandomNavmeshLocation(patrolRadius);
                agent.SetDestination(randomPos);
                waitTimer = 0f;
            }
        }

        if (agent.remainingDistance < 0.5f)
            UpdateAnimationState(DogState.Idle);
        else
            UpdateAnimationState(DogState.Walk);
    }

    public void HuntPlayer()
    {
        if (playerHide != null && playerHide.IsHiding())
        {
            Patrol();
            return;
        }

        if (!canHunt || player == null || huntTarget != Vector3.zero) return;

        huntTarget = player.position;
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);

        if (!isReachPlayer) UpdateAnimationState(DogState.Run);

        canHunt = false;
        StartCoroutine(ResetHuntCooldown());
    }


    // --------------------------- //
    // ATTACK
    // --------------------------- //
    IEnumerator AttackPlayer()
    {
        while (true)
        {
            // Nếu player trốn thì dừng attack luôn
            if (playerHide != null && playerHide.IsHiding())
            {
                StopAttack();
                yield break; // thoát khỏi coroutine
            }

            if (Vector3.Distance(transform.position, player.position) > attackRange)
            {
                StopAttack();
                yield break;
            }

            int damage = Random.Range(1, 5);

            HealthManager hm = player.GetComponent<HealthManager>();
            if (hm != null) hm.UpdateHealthUI(damage);

            yield return new WaitForSeconds(attackCooldown);
        }
    }

    private void StopAttack()
    {
        isReachPlayer = false;

        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        agent.isStopped = false;
        UpdateAnimationState(isPlayerInDetection ? DogState.Run : DogState.Walk);
    }


    // --------------------------- //
    // HELPERS
    // --------------------------- //
    private Vector3 RandomNavmeshLocation(float radius)
    {
        Vector3 randomDirection = Random.insideUnitSphere * radius;
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, radius, NavMesh.AllAreas))
            return hit.position;

        return transform.position;
    }

    IEnumerator ResetHuntCooldown()
    {
        yield return new WaitForSeconds(huntCooldown);
        canHunt = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            agent.speed = patrolSpeed;
            StopAttack();

            // Reset lại NavMesh để không còn giữ path chase cũ
            agent.ResetPath();

            // Ép chuyển sang patrol liền
            waitTimer = waitTime;
            Patrol();
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius + detectionBuffer);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);
    }

    private void UpdateAnimationState(DogState newState)
    {
        if (dogAnimator == null || currentState == newState) return;

        currentState = newState;

        dogAnimator.SetBool("isIdle", false);
        dogAnimator.SetBool("isWalk", false);
        dogAnimator.SetBool("isRun", false);

        if (newState == DogState.Idle)
            dogAnimator.SetBool("isIdle", true);
        else if (newState == DogState.Walk)
            dogAnimator.SetBool("isWalk", true);
        else if (newState == DogState.Run)
            dogAnimator.SetBool("isRun", true);
        else if (newState == DogState.Attack)
            dogAnimator.SetTrigger("Attack");
    }
}
