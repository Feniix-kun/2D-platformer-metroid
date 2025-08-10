using UnityEngine;
using System.Collections;
using UnityEngine.LowLevel;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class EnemiesController : MonoBehaviour
{
    public enum EnemyState { Idle, Patrol, Chase, Dead, TakeHit, Attack }
    private EnemyState currentState = EnemyState.Idle;

    [Header("Movement")]
    [SerializeField] private float patrolRange = 3f;
    private float moveSpeed;

    [Header("Timer")]
    [SerializeField] private float minTimeRange = 3f;
    [SerializeField] private float maxTimeRange = 7f;

    [SerializeField] private EnemiesData enemiesData;
    [SerializeField] private EnemyAttack enemyAttack;
    [SerializeField] private PlayerDamageHandler playerDamageHandler;
    [SerializeField] private PlayerQuestLog playerQuestLog;
    [SerializeField] private string enemyTag;
    private bool hasReported = false;

    public Rigidbody2D.SlideMovement slideCfg = new Rigidbody2D.SlideMovement();

    private Animator animator;
    private Rigidbody2D rb;

    private Vector3 spawnPoint, targetPoint;
    private bool moveRight, isMoving;

    public bool IsDead { get; set; }

    private Coroutine patrolCoroutine;

    private Transform playerTransform;

    public bool IsHit { get; set; }
    private EnemyState previousState;

    private bool isPlayerInRange;
    private bool isDropCoin;
    [SerializeField] private Coin coinPrefab;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        slideCfg.surfaceSlideAngle = 60f;
        slideCfg.gravity = Physics2D.gravity;
        slideCfg.gravitySlipAngle = 70f;
        slideCfg.maxIterations = 2;
        slideCfg.useSimulationMove = true;
    }

    private void Start()
    {
        if(playerDamageHandler == null)
        {
            playerDamageHandler = FindAnyObjectByType<PlayerDamageHandler>();
        }
        if(playerQuestLog == null)
        {
            playerQuestLog = FindAnyObjectByType<PlayerQuestLog>();
        }
        spawnPoint = transform.position;
        moveSpeed = enemiesData.moveSpeed;
        ChangeState(EnemyState.Patrol);
    }

    private void FixedUpdate()
    {
        if (IsDead)
        {
            if (!hasReported)
            {
                hasReported = true;
                playerQuestLog.ReportProgress(enemyTag);
            }
            ChangeState(EnemyState.Dead);
            return;
        }
        if (playerDamageHandler.IsDead)
        {
            isPlayerInRange = false;
            playerTransform = null;
            OnAttackEnd();
            ChangeState(EnemyState.Idle);
        }
        if (enemyAttack.IsAttack)
        {
            ChangeState(EnemyState.Attack);
            return;
        }
        if (IsHit && currentState != EnemyState.TakeHit)
        {
            ChangeState(EnemyState.TakeHit);
            return;
        }
        if (playerTransform != null && currentState != EnemyState.Chase && !IsHit && !enemyAttack.IsAttack)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        switch (currentState)
        {
            case EnemyState.Patrol:
                if (!isMoving || IsDead) return;
                PatrolMove();
                break;

            case EnemyState.Chase:
                if (playerTransform == null || IsDead) return;
                ChaseMove();
                break;
        }
    }

    private void PatrolMove()
    {
        Vector2 desiredVel = new Vector2((targetPoint.x - rb.position.x) > 0 ? moveSpeed : -moveSpeed, 0f);
        rb.Slide(desiredVel, Time.fixedDeltaTime, slideCfg);
    }

    private void ChaseMove()
    {
        Vector2 direction = (playerTransform.position - transform.position).normalized;
        Vector2 desiredVel = new Vector2(direction.x * moveSpeed, 0f);
        rb.Slide(desiredVel, Time.fixedDeltaTime, slideCfg);
        FlipSprite(direction.x);
    }

    private IEnumerator PatrolRoutine()
    {
        while (currentState == EnemyState.Patrol || !IsDead)
        {
            yield return new WaitForSeconds(Random.Range(minTimeRange, maxTimeRange));
            Move();
            yield return new WaitUntil(() => Vector2.Distance(rb.position, new Vector2(targetPoint.x, rb.position.y)) < 0.1f);

            animator.SetBool("isMoving", false);
            isMoving = false;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Move()
    {
        moveRight = !moveRight;
        float dir = moveRight ? 1f : -1f;
        float range = Random.Range(patrolRange * 0.3f, patrolRange);
        float targetX = Mathf.Clamp(spawnPoint.x + dir * range, spawnPoint.x - patrolRange, spawnPoint.x + patrolRange);
        targetPoint = new Vector3(targetX, spawnPoint.y, spawnPoint.z);
        dir = Mathf.Sign(targetPoint.x - transform.position.x);
        FlipSprite(dir);
        animator.SetBool("isMoving", true);
        isMoving = true;
    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;
        if (IsDead && newState != EnemyState.Dead) return;
        if (newState != EnemyState.TakeHit)
            previousState = currentState;

        isMoving = false;
        rb.linearVelocity = Vector2.zero;
        currentState = newState;
        if (patrolCoroutine != null)
        {
            StopCoroutine(patrolCoroutine);
            patrolCoroutine = null;
        }

        switch (newState)
        {
            case EnemyState.Patrol:
                patrolCoroutine = StartCoroutine(PatrolRoutine());
                animator.SetBool("isMoving", false);
                break;

            case EnemyState.Chase:
                animator.SetBool("isMoving", true);
                break;

            case EnemyState.Dead:
                animator.SetTrigger("die");
                gameObject.layer = LayerMask.NameToLayer("DeadEnemy");
                break;

            case EnemyState.Idle:
                animator.SetBool("isMoving", false);
                break;

            case EnemyState.TakeHit:
                animator.SetTrigger("takeHit");
                break;

            case EnemyState.Attack:
                animator.SetTrigger("Attack");
                break;
        }
    }

    private void FlipSprite(float dir)
    {
        var scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(dir);
        transform.localScale = scale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !IsDead)
        {
            isPlayerInRange = true;
            playerTransform = other.transform;
            ChangeState(EnemyState.Chase);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.transform == playerTransform && !enemyAttack.IsAttack && !IsDead)
        {
            isPlayerInRange = false;
            playerTransform = null;
            ChangeState(EnemyState.Patrol);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isPlayerInRange && !IsDead)
        {
            isPlayerInRange = true;
            playerTransform = other.transform;
            ChangeState(EnemyState.Chase);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!isMoving) return;
        if (!other.collider.CompareTag("EdgePoint")) return;

        float remainingDistance = Mathf.Abs(targetPoint.x - rb.position.x);
        moveRight = !moveRight;

        float dir = moveRight ? 1f : -1f;
        float targetX = Mathf.Clamp(rb.position.x + dir * remainingDistance, spawnPoint.x - patrolRange, spawnPoint.x + patrolRange);

        targetPoint = new Vector3(targetX, spawnPoint.y, spawnPoint.z);
        FlipSprite(dir);
        moveRight = !moveRight;
    }

    public void OnHitAnimationEnd()
    {
        IsHit = false;
        ChangeState(previousState);
    }

    public void OnAttackEnd()
    {
        enemyAttack.OnAttackEnd();
    }

    public void OnDealDamage()
    {
        enemyAttack.DealDamage();
    }

    public void DropCoin()
    {
        if (coinPrefab != null)
        {
            Debug.Log("coin");
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
            coinPrefab.SetValue(enemiesData.coinValue);
        }
    }
}
