using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerRespawn : MonoBehaviour
{
    private const int MaxHealth = 3;
    private const float InvulnerabilitySeconds = 1f;
    private const float KnockbackSeconds = 0.18f;

    [SerializeField] private float abyssY = -50f;

    private Rigidbody2D body;
    private HealthBar healthBar;
    private ShadowDash shadowDash;
    private float invulnerableUntil;
    private float knockbackUntil;
    private bool restarting;

    public int CurrentHealth { get; private set; } = MaxHealth;
    public bool IsKnockedBack => Time.time < knockbackUntil;

    public float InvulnerabilityRemaining => Mathf.Max(0f, invulnerableUntil - Time.time);

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        shadowDash = GetComponent<ShadowDash>();
    }

    private void Start()
    {
        healthBar = FindFirstObjectByType<HealthBar>();
        healthBar?.UpdateHeartsUI(CurrentHealth);
    }

    private void FixedUpdate()
    {
        if (body.position.y < abyssY)
        {
            RestartLevel();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckSpike(other, other.ClosestPoint(body.position));
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckSpike(other, other.ClosestPoint(body.position));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckSpike(collision.collider, collision.GetContact(0).point);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckSpike(collision.collider, collision.GetContact(0).point);
    }

    private void CheckSpike(Collider2D hazard, Vector2 hitPoint)
    {
        if (restarting || !hazard.CompareTag("Spike"))
        {
            return;
        }

        // The active shadow form protects until its timer expires, including
        // the period after fast dash movement has ended.
        if (shadowDash != null && shadowDash.IsShadowFormActive)
        {
            return;
        }

        if (Time.time < invulnerableUntil)
        {
            return;
        }

        CurrentHealth--;
        healthBar?.UpdateHeartsUI(CurrentHealth);
        if (CurrentHealth == 0)
        {
            RestartLevel();
            return;
        }

        invulnerableUntil = Time.time + InvulnerabilitySeconds;
        knockbackUntil = Time.time + KnockbackSeconds;

        float horizontalOffset = body.position.x - hitPoint.x;
        float direction = Mathf.Abs(horizontalOffset) > 0.01f
            ? Mathf.Sign(horizontalOffset)
            : -Mathf.Sign(transform.localScale.x);
        body.linearVelocity = new Vector2(direction * 5f, 5f);
    }

    private void RestartLevel()
    {
        if (restarting)
        {
            return;
        }

        restarting = true;
        shadowDash?.Cancel();
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
