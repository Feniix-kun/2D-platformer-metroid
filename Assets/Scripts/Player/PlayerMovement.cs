using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private float horizontalMovement;
    private bool isFacingRight = false;
    public float jumpPower = 5f;
    private bool _isGrounded;
    public bool IsGrounded => _isGrounded;
    public bool isDie { get; set; }
    public bool isJump { get; private set; }
    private bool isPlayAnimDead = false;

    private Animator animator;
    public Rigidbody2D rb;

    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerDamageHandler playerDamageHandler;
    [SerializeField] private Transform leftFoot, centerFoot, rightFoot;
    [SerializeField] private float rayLength = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    public bool IsKnockedback { get; private set; }
    private float knockbackDuration = 0.5f;
    private float knockbackTimer = 0f;
    private bool isDialogue;



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerAttack = GetComponent<PlayerAttack>();
    }
    private void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (isDie) return;
        _isGrounded = CheckGround();
        if (!playerDamageHandler.shortHit)
        {
            animator.SetFloat("xVelocity", Math.Abs(rb.linearVelocityX));
        }
        animator.SetFloat("xVelocity", Math.Abs(rb.linearVelocityX));
        animator.SetFloat("yVelocity", rb.linearVelocityY);
        animator.SetBool("isGrounded", _isGrounded);
        FlipSprite();
        if (playerAttack != null && playerAttack.IsAttacking)
        {
            return;
        }
        if (_isGrounded)
        {
            animator.SetBool("canAttack", true);
        }
        else
        {
            animator.SetBool("canAttack", false);
        }
    }

    private void FixedUpdate()
    {
        if (isDialogue)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }
        if (IsKnockedback)
        {
            if (isDie)
            {
                gameObject.layer = LayerMask.NameToLayer("DeadPlayer");
            }
            knockbackTimer -= Time.fixedDeltaTime;
            if (knockbackTimer <= 0f)
            {
                IsKnockedback = false;
            }
            if (isDie && !IsKnockedback)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            return;
        }
        if (isDie)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (!isPlayAnimDead)
            {
                isPlayAnimDead = true;
                animator.SetTrigger("die");
            }
            return;
        }

        if (_isGrounded && rb.linearVelocityY <= 0.01f)
        {
            isJump = false;
        }

        float moveX = 0f;

        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            moveX = -1f;
        else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            moveX = 1f;

        if (playerAttack != null && playerAttack.IsAttacking)
            moveX = 0f;

        horizontalMovement = moveX;
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (IsKnockedback || isDie) return;
        horizontalMovement = context.ReadValue<Vector2>().x;
    }
    public void Jump(InputAction.CallbackContext context)
    {
        if (IsKnockedback || isDie || playerAttack.IsAttacking || isDialogue) return;
        if (context.performed && _isGrounded)
        {
            isJump = true;
            rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            _isGrounded = false;
            animator.SetTrigger("jump");
        }
    }

    private void FlipSprite()
    {
        if (horizontalMovement > 0.01f && isFacingRight || horizontalMovement < -0.01f && !isFacingRight)
        {
            isFacingRight = !isFacingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    private bool CheckGround()
    {
        Vector2[] origins = {
        leftFoot.position,
        centerFoot.position,
        rightFoot.position
    };

        foreach (var origin in origins)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayLength, groundLayer);
            Debug.DrawRay(origin, Vector2.down * rayLength, hit ? Color.green : Color.red);
            if (hit.collider != null) return true;
        }
        return false;
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        playerAttack.CancelAttack();
        IsKnockedback = true;
        knockbackTimer = knockbackDuration;
        horizontalMovement = 0f;
        if (isDie)
        {
            animator.SetTrigger("die");
        } else
        {
            animator.SetTrigger("hitLong");
        }
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }

    public void GetHit()
    {
        if (!IsKnockedback && !playerAttack.IsAttacking)
        {
            animator.SetTrigger("takeDamage");
            playerAttack.CancelAttack();
        }
    }

    public void Die()
    {
        isDie = true;
        horizontalMovement = 0f;
        animator.SetTrigger("die");
    }

    public void SetIsDialogue(bool isDialogue)
    {
        this.isDialogue = isDialogue;
    }

    public bool GetIsDialogue()
    {
        return isDialogue;
    }

}

