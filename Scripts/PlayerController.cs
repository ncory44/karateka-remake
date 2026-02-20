using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public enum PlayerState { Idle, Moving, Kicking, FightReady }
    private PlayerState currentState = PlayerState.Idle;

    public float moveSpeed = 5f;
    public float fightMoveSpeed = 2f;
    public float kickRange = 1f;
    public Transform punchOrigin;
    public Sprite deathSprite;
    public AudioClip kickSound;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private float moveInput;
    private Animator animator;
    private AudioSource audioSource;

    private bool isPunching = false;
    private float punchCooldown = 0.3f;
    private float punchTimer = 0f;

    private bool hasHeadband = false;
    private bool inFightStance = false;
    public int playerHealth = 3;

    private bool isKicking = false;
    private float kickCooldown = 0.4f;
    private float kickTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        HandleInput();
        animator.SetBool("IsRunning", Mathf.Abs(moveInput) > 0.1f);
        HandleKickCooldown();
    }

    void FixedUpdate()
    {
        HandleState();
    }

    void HandleInput()
    {
        float rawInput = Input.GetAxisRaw("Horizontal");

        if (rawInput < 0 && !inFightStance)
            moveInput = 0f;
        else
            moveInput = rawInput;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (hasHeadband && !inFightStance)
            {
                Debug.Log("Spacebar pressed, entering fight stance.");
                EnterFightStance();
            }
            else if (hasHeadband && inFightStance)
            {
                Debug.Log("Spacebar pressed, exiting fight stance.");
                ExitFightStance();
            }
        }

        if (Input.GetKeyDown(KeyCode.E) && inFightStance && !isKicking)
        {
            currentState = PlayerState.Kicking;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(DefeatPlayer());
        }
    }

    void HandleState()
    {
        bool isMoving = Mathf.Abs(moveInput) > 0.1f;

        switch (currentState)
        {
            case PlayerState.Idle:
                rb.velocity = new Vector2(0, rb.velocity.y);
                animator.SetBool("IsFighting", false);
                animator.SetBool("IsRunning", false);
                if (isMoving)
                    currentState = PlayerState.Moving;
                break;

            case PlayerState.Moving:
                float speed = inFightStance ? fightMoveSpeed : moveSpeed;
                rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);
                animator.SetBool("IsFighting", false);
                animator.SetBool("IsRunning", true);
                if (!isMoving)
                    currentState = PlayerState.Idle;
                break;

            case PlayerState.FightReady:
                rb.velocity = new Vector2(moveInput * fightMoveSpeed, rb.velocity.y);
                animator.SetBool("IsFighting", true);
                break;

            case PlayerState.Kicking:
                DoKick();
                animator.SetTrigger("Kick");
                StartCoroutine(ResetKickTrigger());
                isKicking = true;
                break;
        }
    }

    IEnumerator ResetKickTrigger()
    {
        yield return new WaitForSeconds(0.1f);
        animator.ResetTrigger("Kick");
    }

    public void TakeDamage(int amount, Transform attacker)
    {
        playerHealth -= amount;
        Debug.Log("Player hit! Remaining health: " + playerHealth);

        if (playerHealth <= 0)
        {
            Debug.Log("Player defeated!");
            animator.enabled = false;
            spriteRenderer.sprite = deathSprite;
            StartCoroutine(DefeatPlayer());
        }
        else
        {
            StartCoroutine(ApplyKnockback(attacker));
        }
    }

    private IEnumerator ApplyKnockback(Transform attacker)
    {
        Vector2 knockDir = (transform.position - attacker.position).normalized;
        rb.AddForce(knockDir * 4f, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.4f);
    }

    void HandleKickCooldown()
    {
        if (isKicking)
        {
            kickTimer += Time.deltaTime;
            if (kickTimer >= kickCooldown)
            {
                isKicking = false;
                kickTimer = 0f;
                currentState = PlayerState.FightReady;
            }
        }
    }

    void DoKick()
    {
        StartCoroutine(DelayedKickImpact());
    }

    IEnumerator DelayedKickImpact()
    {
        yield return new WaitForSeconds(0.2f); // Delay for kick impact timing

        Vector2 direction = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
        Debug.DrawRay(punchOrigin.position, direction * kickRange, Color.blue, 1f);

        RaycastHit2D hit = Physics2D.Raycast(punchOrigin.position, direction, kickRange);
        if (hit.collider != null && hit.collider.CompareTag("Enemy"))
        {
            Debug.Log("Kick hit enemy!");
            if (kickSound != null)
                audioSource.PlayOneShot(kickSound);
            hit.collider.GetComponent<EnemyFSM>()?.TakeDamage(1, transform);
        }
        else
        {
            Debug.Log("Kick missed.");
        }
    }

    void EnterFightStance()
    {
        inFightStance = true;
        currentState = PlayerState.FightReady;
        animator.SetBool("IsFighting", true);
    }

    void ExitFightStance()
    {
        inFightStance = false;
        currentState = PlayerState.Idle;
        animator.SetBool("IsFighting", false);
    }

    public void EquipHeadband()
    {
        hasHeadband = true;
        Debug.Log("Headband equipped — fight stance now available!");
    }

    IEnumerator DefeatPlayer()
    {
        yield return new WaitForSeconds(1.0f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
    }

    public IEnumerator HideTextboxAfterDelay(GameObject box, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (box != null)
        {
            box.SetActive(false);
            Debug.Log("Textbox hidden by PlayerController.");
        }
    }
}
