using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private const float MovingThreshold = 0.1f;
    private const float BlinkInterval = 0.15f;
    private const float DashOpacity = 0.7f;
    private const float DashBlinkOpacity = 0.4f;

    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    private static readonly int IsJumping = Animator.StringToHash("IsJumping");

    private Rigidbody2D body;
    private Animator animator;
    private PlayerMovement2D movement;
    private PlayerRespawn health;
    private ShadowDash dash;
    private SpriteRenderer characterSprite;
    private float originalAlpha;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement2D>();
        health = GetComponent<PlayerRespawn>();
        dash = GetComponent<ShadowDash>();
        animator = GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogError("Missing character Animator.", this);
            return;
        }

        characterSprite = animator.GetComponent<SpriteRenderer>();
        if (characterSprite != null)
        {
            originalAlpha = characterSprite.color.a;
        }
    }

    private void Update()
    {
        if (animator == null || movement == null)
        {
            return;
        }

        Vector2 velocity = body.linearVelocity;
        bool airborne = velocity.y > MovingThreshold || !movement.HasGroundContact();
        animator.SetBool(IsJumping, airborne);
        animator.SetBool(IsMoving, Mathf.Abs(velocity.x) > MovingThreshold);
    }

    private void LateUpdate()
    {
        if (characterSprite == null)
        {
            return;
        }

        bool shadowForm = dash != null && dash.IsShadowFormActive;
        float immunity = health != null ? health.InvulnerabilityRemaining : 0f;
        bool blinkLow = Mathf.CeilToInt(immunity / BlinkInterval) % 2 != 0;
        float opacity = shadowForm
            ? (blinkLow ? DashBlinkOpacity : DashOpacity)
            : (blinkLow ? 0f : 1f);
        SetOpacity(opacity);
    }

    private void OnDisable()
    {
        if (characterSprite != null)
        {
            SetOpacity(1f);
        }
    }

    private void SetOpacity(float multiplier)
    {
        Color color = characterSprite.color;
        float alpha = originalAlpha * multiplier;
        if (color.a != alpha)
        {
            color.a = alpha;
            characterSprite.color = color;
        }
    }
}
