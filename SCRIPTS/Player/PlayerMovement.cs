using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 3.5f;

    [Header("Punch")]
    public float punchForwardSpeed = 0f;
    public float punchMoveTime = 0.12f;

    [Header("Fall")]
    public float fallMultiplier = 2f;
    public float airSlideFallSpeed = -10f;

    public Transform groundCheck;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private Transform visual;

    private float horizontal;
    private bool isGrounded;
    private bool wasGrounded;

    // 90 = right
    // -90 = left
    private float facingY = 90f;

    private float punchTimer = 0f;

    // Prevents Punch from being triggered repeatedly
    private bool attackTriggered = false;

    // True when S was pressed while in the air
    private bool airSlide = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        visual = animator.transform;

        visual.localRotation = Quaternion.Euler(
            0f,
            facingY,
            0f
        );

        wasGrounded = true;
    }

    void Update()
    {
        // =====================================================
        // MOVEMENT
        // A / D
        // =====================================================

        horizontal = Input.GetAxisRaw("Horizontal");

        // =====================================================
        // GROUND CHECK
        // =====================================================

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            0.08f,
            groundLayer
        );

        // =====================================================
        // LANDING
        // =====================================================

        if (!wasGrounded && isGrounded)
        {
            if (airSlide)
            {
                // S was pressed in the air.
                // Slide immediately when touching ground.
                animator.SetTrigger("Slide");

                airSlide = false;
            }
            else
            {
                animator.SetTrigger("Land");
            }
        }

        wasGrounded = isGrounded;

        // =====================================================
        // RUN ANIMATION
        // =====================================================

        animator.SetFloat(
            "Speed",
            Mathf.Abs(horizontal)
        );

        // =====================================================
        // REMEMBER FACING DIRECTION
        // =====================================================

        if (horizontal > 0)
        {
            facingY = 90f;
        }
        else if (horizontal < 0)
        {
            facingY = -90f;
        }

        // =====================================================
        // JUMP
        // W
        // =====================================================

        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            animator.SetTrigger("Jump");

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }

        // =====================================================
        // PUNCH → KICK → PUNCH → KICK
        // LEFT MOUSE BUTTON
        // =====================================================

        if (Input.GetMouseButton(0))
        {
            AnimatorStateInfo state =
                animator.GetCurrentAnimatorStateInfo(0);

            // Start Punch
            if ((state.IsName("Idle") || state.IsName("Run"))
                && !attackTriggered)
            {
                animator.SetTrigger("Punch");
                attackTriggered = true;
            }

            // Punch → Kick
            if (state.IsName("Punch")
                && state.normalizedTime >= 0.8f)
            {
                animator.SetTrigger("Kick");
                attackTriggered = false;
            }

            // Kick → Punch
            if (state.IsName("Kick")
                && state.normalizedTime >= 0.8f)
            {
                animator.SetTrigger("Punch");
                attackTriggered = false;
            }
        }
        else
        {
            // Mouse released
            attackTriggered = false;
        }

        // =====================================================
        // BLOCK
        // RIGHT MOUSE BUTTON
        // =====================================================

        if (Input.GetMouseButton(1))
        {
            animator.SetBool(
                "IsBlocking",
                true
            );
        }
        else
        {
            animator.SetBool(
                "IsBlocking",
                false
            );
        }

        // =====================================================
        // SLIDE / AIR DROP
        // S
        // =====================================================

        if (Input.GetKeyDown(KeyCode.S))
        {
            if (!isGrounded)
            {
                // Remember that we want to slide
                // when we reach the ground.
                airSlide = true;

                // Force player downward quickly.
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    airSlideFallSpeed
                );
            }
            else
            {
                // Normal ground slide.
                animator.SetTrigger("Slide");
            }
        }

        // =====================================================
        // PUNCH TIMER
        // =====================================================

        if (punchTimer > 0f)
        {
            punchTimer -= Time.deltaTime;
        }
    }

    void LateUpdate()
    {
        AnimatorStateInfo state =
            animator.GetCurrentAnimatorStateInfo(0);

        // Kick = Y 180
        if (state.IsName("Kick"))
        {
            visual.localRotation = Quaternion.Euler(
                0f,
                180f,
                0f
            );
        }
        else
        {
            // Normal facing rotation
            visual.localRotation = Quaternion.Euler(
                0f,
                facingY,
                0f
            );
        }
    }

    void FixedUpdate()
    {
        // =====================================================
        // FASTER FALLING
        // =====================================================

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity +=
                Vector2.up *
                Physics2D.gravity.y *
                fallMultiplier *
                Time.fixedDeltaTime;
        }

        // =====================================================
        // BLOCK = STOP MOVEMENT
        // =====================================================

        if (Input.GetMouseButton(1))
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );

            return;
        }

        // =====================================================
        // NORMAL MOVEMENT
        // =====================================================

        float currentSpeed =
            horizontal * moveSpeed;

        // =====================================================
        // PUNCH MOVEMENT
        // =====================================================

        if (punchTimer > 0f)
        {
            if (facingY > 0)
            {
                currentSpeed += punchForwardSpeed;
            }
            else
            {
                currentSpeed -= punchForwardSpeed;
            }
        }

        rb.linearVelocity = new Vector2(
            currentSpeed,
            rb.linearVelocity.y
        );
    }
}