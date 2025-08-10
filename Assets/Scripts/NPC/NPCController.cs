using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class NPCController : MonoBehaviour, IMovementPause
{
    [Header("Movement")]
    [SerializeField] private float patrolRange = 3f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float forceMultiplier = 50f;

    [Header("Timer")]
    [SerializeField] private float minTimeRange = 3f;
    [SerializeField] private float maxTimeRange = 7f;

    private bool isDialogue;

    private Animator animator;
    private Rigidbody2D rb;

    private Vector3 spawnPoint;
    private Vector3 targetPoint;
    private bool moveRight;
    private bool isMoving;

    private Coroutine patrolCoroutine;
    private bool wasMovingBeforeDialogue;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

    }

    private void Start()
    {
        spawnPoint = transform.position;
        patrolCoroutine = StartCoroutine(PatrolRoutine());
    }

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            float wait = Random.Range(minTimeRange, maxTimeRange);
            yield return new WaitForSeconds(wait);

            Move();

            yield return new WaitUntil(() =>
                Vector3.Distance(transform.position, targetPoint) < 0.1f);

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

        float targetX = Mathf.Clamp(spawnPoint.x + dir * range,
                                    spawnPoint.x - patrolRange,
                                    spawnPoint.x + patrolRange);

        targetPoint = new Vector3(targetX, spawnPoint.y, spawnPoint.z);
        FlipSprite(dir);
        animator.SetBool("isMoving", true);
        isMoving = true;
    }

    private void FixedUpdate()
    {
        if (!isMoving)
            return;

        Vector2 currentPos = rb.position;
        Vector2 targetPos = new Vector2(targetPoint.x, targetPoint.y);

        Vector2 direction = (targetPos - currentPos).normalized;

        float distance = Vector2.Distance(currentPos, targetPos);

        if (distance < 0.1f)
        {
            rb.linearVelocity = Vector2.zero;
            isMoving = false;
            animator.SetBool("isMoving", false);
            return;
        }

        Vector2 force = direction * moveSpeed * forceMultiplier;
        rb.AddForce(force);

        float maxSpeed = moveSpeed;
        Vector2 clampedVelocity = rb.linearVelocity;

        if (Mathf.Abs(rb.linearVelocityX) > maxSpeed)
            clampedVelocity.x = Mathf.Sign(rb.linearVelocityX) * maxSpeed;

        if (Mathf.Abs(rb.linearVelocityY) > maxSpeed)
            clampedVelocity.y = Mathf.Sign(rb.linearVelocityY) * maxSpeed;

        rb.linearVelocity = clampedVelocity;
    }

    private void FlipSprite(float dir)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(dir);
        transform.localScale = scale;
    }

    public void SetIsDialogue(bool isDialogue)
    {
        this.isDialogue = isDialogue;

        if (isDialogue)
        {
            wasMovingBeforeDialogue = isMoving;

            if (patrolCoroutine != null)
            {
                StopCoroutine(patrolCoroutine);
                patrolCoroutine = null;
            }

            rb.linearVelocity = Vector2.zero;
            isMoving = false;
            animator.SetBool("isMoving", false);
        }
        else
        {
            if (patrolCoroutine == null)
            {
                patrolCoroutine = StartCoroutine(PatrolRoutine());
            }

            if (wasMovingBeforeDialogue &&
                Vector3.Distance(transform.position, targetPoint) > 0.1f)
            {
                isMoving = true;
                animator.SetBool("isMoving", true);
            }
            else
            {
                isMoving = false;
                animator.SetBool("isMoving", false);
            }
        }
    }
}

