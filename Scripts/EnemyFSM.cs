using System.Collections;
using UnityEngine;

public class EnemyFSM : MonoBehaviour
{
    public enum EnemyState { Idle, FightReady, Kicking, Stunned, Defeated }
    private EnemyState currentState = EnemyState.Idle;

    public float detectionRange = 3f;
    public float kickRange = 1.2f;
    public float moveSpeed = 1f;
    public float kickCooldown = 2f;
    public int maxHealth = 3;
    private int currentHealth;

    public Sprite deathSprite; // Assign in Inspector
    private SpriteRenderer spriteRenderer;

    public Transform player;
    private Animator animator;
    private Rigidbody2D rb;
    private float kickTimer = 0f;
    private bool isKicking = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (currentState == EnemyState.Defeated) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        switch (currentState)
        {
            case EnemyState.Idle:
                if (distanceToPlayer <= detectionRange)
                {
                    currentState = EnemyState.FightReady;
                    animator.SetTrigger("EnterFightStance");
                }
                break;

            case EnemyState.FightReady:
                ApproachPlayer(distanceToPlayer);

                if (distanceToPlayer <= kickRange && kickTimer <= 0f && !isKicking)
                {
                    StartCoroutine(PerformKick());
                }
                else
                {
                    kickTimer -= Time.deltaTime;
                }
                break;

            case EnemyState.Stunned:
                rb.velocity = Vector2.zero;
                break;

            case EnemyState.Kicking:
                break;
        }
    }

    void ApproachPlayer(float distanceToPlayer)
    {
        if (distanceToPlayer > kickRange)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }

    IEnumerator PerformKick()
    {
        currentState = EnemyState.Kicking;
        isKicking = true;
        animator.SetTrigger("Kick");
        rb.velocity = Vector2.zero;

        yield return new WaitForSeconds(0.6f);

        if (Vector2.Distance(transform.position, player.position) <= kickRange)
        {
            Debug.Log("Enemy hit player with kick!");
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage(1, transform);
        }

        kickTimer = kickCooldown;
        isKicking = false;
        currentState = EnemyState.FightReady;
    }

    public void TakeDamage(int amount, Transform attacker)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            currentState = EnemyState.Defeated;
            rb.velocity = Vector2.zero;
            animator.enabled = false; // Stop all animations
            spriteRenderer.sprite = deathSprite; // Show death sprite
            Debug.Log("Enemy defeated!");
        }
        else
        {
            StartCoroutine(ApplyKnockback(attacker));
        }
    }

    IEnumerator ApplyKnockback(Transform attacker)
    {
        currentState = EnemyState.Stunned;
        Vector2 knockDir = (transform.position - attacker.position).normalized;
        rb.AddForce(knockDir * 4f, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.4f);
        currentState = EnemyState.FightReady;
    }
}
