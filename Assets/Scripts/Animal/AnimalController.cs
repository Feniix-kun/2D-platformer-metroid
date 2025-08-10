using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class AnimalMovement : MonoBehaviour, IMovementPause
{
    [Header("Movement")]
    [SerializeField] private float patrolRange = 3f;
    [SerializeField] private float moveSpeed = 2f;

    [Header("Timer")]
    [SerializeField] private float minTimeRange = 3f;
    [SerializeField] private float maxTimeRange = 7f;

    private Animator animator;
    private Rigidbody2D rb;

    private Vector3 spawnPoint;
    private Vector3 targetPoint;
    private bool moveRight;
    private bool isDialogue;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        spawnPoint = transform.position;
        targetPoint = spawnPoint;
        StartCoroutine(PatrolRoutine());
    }

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            float wait = Random.Range(minTimeRange, maxTimeRange);
            yield return new WaitForSeconds(wait);

            Move();

            yield return new WaitUntil(() =>
                !isDialogue && Vector3.Distance(transform.position, targetPoint) < 0.05f);

            animator.SetBool("isMoving", false);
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
    }

    private void FixedUpdate()
    {
        if (isDialogue)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        if (!animator.GetBool("isMoving")) return;

        Vector3 newPos = Vector3.MoveTowards(transform.position, targetPoint, moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
    }

    private void FlipSprite(float dir)
    {
        Vector3 scale = transform.localScale;
        scale.x = dir;
        transform.localScale = scale;
    }

    public void SetIsDialogue(bool isDialogue)
    {
        if (isDialogue)
        {
            animator.SetBool("isMoving", false);
        }
        else
        {
            Move();
        }
        this.isDialogue = isDialogue;
    }
}