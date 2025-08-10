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
        //originalColliderSize = boxCollider.size;
    }
    private void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (isDie) return;
        _isGrounded = CheckGround();
        //Debug.Log(isGrounded.ToString());
        if (!playerDamageHandler.shortHit)
        {
            animator.SetFloat("xVelocity", Math.Abs(rb.linearVelocityX));
        }
        animator.SetFloat("xVelocity", Math.Abs(rb.linearVelocityX));
        animator.SetFloat("yVelocity", rb.linearVelocityY);
        animator.SetBool("isGrounded", _isGrounded);
        //animator.SetBool("isJumping", !isGrounded);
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
        Debug.Log("knockback");
        //if (playerAttack.IsAttacking)
        //{
        //    playerAttack.CancelAttack();
        //}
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
        //animator.SetTrigger("hitLong");
        //Debug.Log("test");
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }

    public void GetHit()
    {
        if (!IsKnockedback && !playerAttack.IsAttacking)
        {
            animator.SetTrigger("takeDamage");
            playerAttack.CancelAttack();
            //playerAttack.OnAttackEnd();
        }
        //animator.SetTrigger("takeDamage");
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

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.CompareTag("DeathZone"))
    //    {
    //        Die();
    //    }
    //}
}

//using UnityEngine;
//using UnityEngine.InputSystem;

//public class PlayerMovement : MonoBehaviour
//{
//    public float moveSpeed = 5f;
//    public float jumpPower = 5f;
//    private bool isFacingRight = true;
//    private bool _isGrounded;
//    public bool IsGrounded => _isGrounded;
//    private Animator animator;
//    private Rigidbody2D rb;
//    private PlayerAttack attack;

//    private float horizontalMovement;
//    private Rigidbody2D.SlideResults resultVelocity;

//    [SerializeField] private Transform leftFoot, centerFoot, rightFoot;
//    [SerializeField] private float rayLength = 0.1f;
//    [SerializeField] private LayerMask groundLayer;

//    public Rigidbody2D.SlideMovement slideCfg = new Rigidbody2D.SlideMovement();

//    private void Awake()
//    {
//        rb = GetComponent<Rigidbody2D>();
//        animator = GetComponent<Animator>();
//        attack = GetComponent<PlayerAttack>();

//        slideCfg.surfaceSlideAngle = 60f;
//        slideCfg.gravity = Physics2D.gravity;
//        slideCfg.gravitySlipAngle = 70f;
//        slideCfg.maxIterations = 2;
//        slideCfg.useSimulationMove = true;
//    }

//    private void Update()
//    {
//        _isGrounded = CheckGround();
//        Vector2 velocity = resultVelocity.remainingVelocity;
//        animator.SetFloat("xVelocity", Mathf.Abs(velocity.x));
//        animator.SetFloat("yVelocity", velocity.y);
//        animator.SetBool("isGrounded", _isGrounded);
//        FlipSprite();

//        if (attack != null && attack.IsAttacking)
//        {
//            return;
//        }

//        if (_isGrounded)
//        {
//            animator.SetBool("canAttack", true);
//        }
//        else
//        {
//            animator.SetBool("canAttack", false);
//        }
//    }

//    private void FixedUpdate()
//    {
//        //if (attack != null && attack.IsAttacking)
//        //{
//        //    velocity = Vector2.zero;
//        //}
//        //else
//        //{
//        //    // Используем текущую velocity.y, чтобы сохранить эффект прыжка
//        //    velocity = new Vector2(horizontalMovement * moveSpeed, velocity.y);
//        //}

//        //// Добавим гравитацию вручную, если персонаж не на земле
//        //if (!_isGrounded)
//        //{
//        //    velocity.y -= 9.81f * Time.fixedDeltaTime;
//        //}
//        float moveX = (attack != null && attack.IsAttacking) ? 0f : horizontalMovement;
//        //rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

//        Vector2 desiredVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocityY);

//        resultVelocity = rb.Slide(desiredVelocity, Time.fixedDeltaTime, slideCfg);
//        rb.linearVelocity = resultVelocity.remainingVelocity;
//        Debug.Log(rb.linearVelocityX);
//        Debug.Log(resultVelocity.remainingVelocity.y);
//    }

//    public void Move(InputAction.CallbackContext context)
//    {
//        horizontalMovement = context.ReadValue<Vector2>().x;
//    }

//    public void Jump(InputAction.CallbackContext context)
//    {
//        if (context.performed && _isGrounded)
//        {
//            rb.linearVelocityY = jumpPower;
//            _isGrounded = false;
//            animator.SetTrigger("jump");
//        }
//    }

//    private void FlipSprite()
//    {
//        if (horizontalMovement > 0.01f && !isFacingRight || horizontalMovement < -0.01f && isFacingRight)
//        {
//            isFacingRight = !isFacingRight;
//            Vector3 scale = transform.localScale;
//            scale.x *= -1;
//            transform.localScale = scale;
//        }
//    }

//    private bool CheckGround()
//    {
//        Vector2[] origins = { leftFoot.position, centerFoot.position, rightFoot.position };

//        foreach (var origin in origins)
//        {
//            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayLength, groundLayer);
//            Debug.DrawRay(origin, Vector2.down * rayLength, hit ? Color.green : Color.red);
//            if (hit.collider != null) return true;
//        }
//        return false;
//    }
//}

//using UnityEngine;
//using UnityEngine.InputSystem;
//using static UnityEngine.Rigidbody2D;

//public class PlayerMovement : MonoBehaviour
//{
//    public float moveSpeed = 5f;
//    private float horizontalMovement;
//    private bool isFacingRight = true;
//    public float jumpPower = 5f;
//    private bool isJump = false;
//    private bool _isGrounded;
//    public bool IsGrounded => _isGrounded;
//    private Animator animator;

//    public Rigidbody2D rb;

//    private PlayerAttack attack;

//    [SerializeField] private Transform leftFoot, centerFoot, rightFoot;
//    [SerializeField] private float rayLength = 0.2f;
//    [SerializeField] private LayerMask groundLayer;

//    [SerializeField] private Rigidbody2D.SlideMovement slideCfg;
//    private Rigidbody2D.SlideResults slideRes;
//    private Vector2 prevPos;
//    private void Start()
//    {
//        prevPos = rb.position;
//    }

//    private void Awake()
//    {
//        rb = GetComponent<Rigidbody2D>();
//        animator = GetComponent<Animator>();
//        attack = GetComponent<PlayerAttack>();

//        slideCfg.surfaceSlideAngle = 60f;
//        slideCfg.gravity = Physics2D.gravity;
//        slideCfg.gravitySlipAngle = 70f;
//        slideCfg.maxIterations = 2;
//        slideCfg.useSimulationMove = true;


//        //// �������������� ������������ ����������
//        //slideCfg = new Rigidbody2D.SlideMovement
//        //{
//        //    surfaceSlideAngle = 45f, // ������������ ���� ����������� ��� ����������
//        //    maxIterations = 5, // ������������ ���������� �������� ����������
//        //    gravity = Physics2D.gravity, // ����������
//        //    gravitySlipAngle = 60f, // ���� ���������� ��� �������� ����������
//        //    useSimulationMove = true // ������������ MovePosition ��� �����������
//        //};
//    }

//    void Update()
//    {
//        //Vector2 currentPos = rb.position;
//        //Vector2 vel = (currentPos - prevPos) / Time.deltaTime;
//        //_isGrounded = CheckGround();
//        //animator.SetFloat("xVelocity", Mathf.Abs(vel.x));
//        //animator.SetFloat("yVelocity", vel.y);
//        //prevPos = currentPos;
//        ////animator.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocity.x));
//        ////animator.SetFloat("yVelocity", rb.linearVelocity.y);
//        //animator.SetBool("isGrounded", _isGrounded);
//        //Debug.Log(vel.x);
//        //Debug.Log(Mathf.Abs(vel.x));
//        //FlipSprite();

//        if (attack != null && attack.IsAttacking)
//        {
//            return;
//        }

//        if (_isGrounded)
//        {
//            animator.SetBool("canAttack", true);
//        }
//        else
//        {
//            animator.SetBool("canAttack", false);
//        }
//    }

//    private void FixedUpdate()
//    {
//        _isGrounded = CheckGround();
//        float mx = attack != null && attack.IsAttacking ? 0f : horizontalMovement;
//        Vector2 desiredVelocity = new Vector2(horizontalMovement * moveSpeed, rb.linearVelocityY);
//        //if (isJump && rb.linearVelocityY > 0.5f)
//        //{
//        //    rb.linearVelocity = desiredVelocity;
//        //} else
//        //{
//        //    slideRes = rb.Slide(desiredVelocity, Time.fixedDeltaTime, slideCfg);
//        //}

//        if (rb.linearVelocityY == 0f)
//        {
//            slideRes = rb.Slide(desiredVelocity, Time.fixedDeltaTime, slideCfg);

//        }
//        else
//        {
//            rb.linearVelocity = desiredVelocity;
//        }

//        Debug.Log(isJump);
//        Vector2 currentPos = rb.position;
//        Vector2 vel = (currentPos - prevPos) / Time.deltaTime;
//        animator.SetFloat("xVelocity", Mathf.Abs(vel.x));
//        animator.SetFloat("yVelocity", vel.y);
//        prevPos = currentPos;
//        //animator.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocity.x));
//        //animator.SetFloat("yVelocity", rb.linearVelocity.y);
//        animator.SetBool("isGrounded", _isGrounded);
//        Debug.Log(vel.x);
//        Debug.Log(Mathf.Abs(vel.x));
//        FlipSprite(vel.x);

//        // Используем фактическую оставшуюся скорость после Slide

//        //Vector2 velocity = slideRes.remainingVelocity;
//        //animator.SetFloat("xVelocity", Mathf.Abs(velocity.x));
//        //animator.SetFloat("yVelocity", velocity.y);
//        //animator.SetBool("isGrounded", _isGrounded = CheckGround());

//        //float moveX = (attack != null && attack.IsAttacking) ? 0f : horizontalMovement;
//        //Vector2 desiredVel = new Vector2(moveX * moveSpeed, 0f);
//        //slideRes = rb.Slide(desiredVel, Time.fixedDeltaTime, slideCfg);
//        //Vector2 currentPos = rb.position;
//        //Vector2 vel = (currentPos - prevPos) / Time.deltaTime;
//        //_isGrounded = CheckGround();
//        //animator.SetFloat("xVelocity", Mathf.Abs(vel.x));
//        //animator.SetFloat("yVelocity", vel.y);
//        //prevPos = currentPos;
//        ////animator.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocity.x));
//        ////animator.SetFloat("yVelocity", rb.linearVelocity.y);
//        //animator.SetBool("isGrounded", _isGrounded);
//        // Unity сама обработает движение по плоскостям
//        //rb.Slide(desiredVel, Time.fixedDeltaTime, slideCfg);
//        //if (_isGrounded)
//        //{
//        //    // ���������� Slide ��� ��������
//        //    Vector2 desiredVelocity = new Vector2(horizontalMovement * slideSpeed, rb.linearVelocity.y);
//        //    slideRes = rb.Slide(desiredVelocity, Time.fixedDeltaTime, slideCfg);
//        //    rb.Slide(desiredVelocity, Time.fixedDeltaTime, slideCfg);
//        //}
//        //else
//        //{
//        //    // ���� �� �� �����, ��������� ������� ��������
//        //    float moveX = (attack != null && attack.IsAttacking) ? 0f : horizontalMovement;
//        //    rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
//        //}
//    }

//    public void Move(InputAction.CallbackContext context)
//    {
//        horizontalMovement = context.ReadValue<Vector2>().x;
//    }

//    public void Jump(InputAction.CallbackContext context)
//    {
//        if (context.performed && _isGrounded)
//        {
//            isJump = true;
//            rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
//            _isGrounded = false;
//            animator.SetTrigger("jump");
//        }
//    }

//    private void FlipSprite(float vel)
//    {
//        if (vel > 0.01f && !isFacingRight || vel < -0.01f && isFacingRight)
//        {
//            isFacingRight = !isFacingRight;
//            Vector3 scale = transform.localScale;
//            scale.x *= -1;
//            transform.localScale = scale;
//        }
//        //if (horizontalMovement > 0.01f && !isFacingRight || horizontalMovement < -0.01f && isFacingRight)
//        //{
//        //    isFacingRight = !isFacingRight;
//        //    Vector3 scale = transform.localScale;
//        //    scale.x *= -1;
//        //    transform.localScale = scale;
//        //}
//    }

//    private bool CheckGround()
//    {
//        Vector2[] origins = { leftFoot.position, centerFoot.position, rightFoot.position };

//        foreach (var origin in origins)
//        {
//            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayLength, groundLayer);
//            Debug.DrawRay(origin, Vector2.down * rayLength, hit ? Color.green : Color.red);
//            if (hit.collider != null)
//            {
//                if (_isGrounded) isJump = false;
//                return true;
//            }
//        }
//        return false;
//    }
//}



//using System;
//using UnityEngine;
//using UnityEngine.InputSystem;

//public class PlayerMovement : MonoBehaviour
//{
//    public float moveSpeed = 5f;
//    private float horizontalMovement;
//    private bool isFacingRight = false;
//    public float jumpPower = 5f;
//    private bool _isGrounded;
//    public bool IsGrounded => _isGrounded;
//    private Animator animator;

//    public Rigidbody2D rb;

//    private PlayerAttack attack;

//    [SerializeField] private Transform leftFoot, centerFoot, rightFoot;
//    [SerializeField] private float rayLength = 0.1f;
//    [SerializeField] private LayerMask groundLayer;
//    // Start is called once before the first execution of Update after the MonoBehaviour is created

//    private void Awake()
//    {
//        rb = GetComponent<Rigidbody2D>();
//        animator = GetComponent<Animator>();
//        attack = GetComponent<PlayerAttack>();
//    }
//    void Start()
//    {
//        //rb = GetComponent<Rigidbody2D>();
//        // animator = GetComponent<Animator>();
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        _isGrounded = CheckGround();
//        //Debug.Log(isGrounded.ToString());
//        animator.SetFloat("xVelocity", Math.Abs(rb.linearVelocityX));
//        animator.SetFloat("yVelocity", rb.linearVelocityY);
//        animator.SetBool("isGrounded", _isGrounded);
//        //animator.SetBool("isJumping", !isGrounded);
//        FlipSprite();
//        if (attack != null && attack.IsAttacking)
//        {
//            return;
//        }
//        if (_isGrounded)
//        {
//            animator.SetBool("canAttack", true);
//        }
//        else
//        {
//            animator.SetBool("canAttack", false);
//        }


//    }

//    private void FixedUpdate()
//    {
//        float moveX = (attack != null && attack.IsAttacking) ? 0f : horizontalMovement;
//        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
//    }

//    public void Move(InputAction.CallbackContext context)
//    {
//        horizontalMovement = context.ReadValue<Vector2>().x;
//    }
//    public void Jump(InputAction.CallbackContext context)
//    {
//        if (context.performed && _isGrounded)
//        {
//            rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
//            _isGrounded = false;
//            animator.SetTrigger("jump");
//            //animator.SetBool("isJumping", true);
//            //animator.SetBool("isJumping", !isGrounded);
//            //animator.SetBool("canAttack", false);
//        }
//    }

//    private void FlipSprite()
//    {
//        if (horizontalMovement > 0.01f && isFacingRight || horizontalMovement < -0.01f && !isFacingRight)
//        {
//            isFacingRight = !isFacingRight;
//            Vector3 scale = transform.localScale;
//            scale.x *= -1;
//            transform.localScale = scale;
//        }
//    }

//    //private void OnCollisionEnter2D(Collision2D collision)
//    //{
//    //    // ��������� ����������� ����� ���������, � �� �������
//    //    if (collision.collider.CompareTag("Ground"))
//    //    {
//    //        isGrounded = true;
//    //        //animator.SetBool("isJumping", false);
//    //        //animator.SetTrigger("jump");
//    //    }
//    //}

//    //private void OnTriggerEnter2D(Collider2D other)
//    //{
//    //    if (other.CompareTag("Ground"))
//    //    {
//    //        animator.SetBool("isGrounded", true);
//    //        //isGrounded = true;
//    //        //animator.SetBool("isJumping", isGrounded);
//    //    }
//    //}

//    //private void OnTriggerExit2D(Collider2D other)
//    //{
//    //    if (other.CompareTag("Ground"))
//    //    {
//    //        animator.SetBool("isGrounded", false);
//    //        //isGrounded = false;
//    //        //animator.SetBool("isJumping", !isGrounded);
//    //    }
//    //}

//    private bool CheckGround()
//    {
//        Vector2[] origins = {
//        leftFoot.position,
//        centerFoot.position,
//        rightFoot.position
//    };

//        foreach (var origin in origins)
//        {
//            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayLength, groundLayer);
//            Debug.DrawRay(origin, Vector2.down * rayLength, hit ? Color.green : Color.red);
//            if (hit.collider != null) return true;
//        }
//        return false;
//    }
//}
