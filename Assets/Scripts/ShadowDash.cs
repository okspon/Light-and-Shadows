using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class ShadowDash : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float speed = 18f;
    [SerializeField, Min(0.01f)] private float duration = 0.16f;
    [SerializeField, Min(0.01f)] private float shadowFormDuration = 1f;
    [SerializeField, Min(0f)] private float cooldown = 1.5f;

    private readonly Collider2D[] barrierHit = new Collider2D[1];
    private Rigidbody2D body;
    private BoxCollider2D bodyCollider;
    private ContactFilter2D barrierFilter;
    private LayerMask originalExclusions;
    private CollisionDetectionMode2D originalDetection;
    private float originalGravity;
    private Vector2 lastClearPosition;
    private float remaining;
    private float readyAt;
    private float shadowFormEndsAt;
    private float direction;
    private bool shadowFormActive;

    public bool IsDashing { get; private set; }
    public bool IsShadowFormActive => shadowFormActive && Time.time < shadowFormEndsAt;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        barrierFilter.SetLayerMask(LayerMask.GetMask("ShadowBarrier"));
        barrierFilter.useTriggers = false;
    }

    private void Update()
    {
        if (shadowFormActive && Time.time >= shadowFormEndsAt)
        {
            EndShadowForm();
        }
    }

    public bool TryStart(float facing)
    {
        if (!isActiveAndEnabled || IsDashing || shadowFormActive || Time.timeScale == 0f || Time.time < readyAt || OverlapsBarrier())
        {
            return false;
        }

        originalGravity = body.gravityScale;
        originalDetection = body.collisionDetectionMode;
        originalExclusions = body.excludeLayers;
        lastClearPosition = body.position;
        direction = Mathf.Sign(facing);
        remaining = duration;
        shadowFormEndsAt = Time.time + shadowFormDuration;
        shadowFormActive = true;
        IsDashing = true;

        body.gravityScale = 0f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.excludeLayers = originalExclusions.value | barrierFilter.layerMask.value;
        return true;
    }

    private void FixedUpdate()
    {
        if (!IsDashing)
        {
            return;
        }

        if (remaining <= 0.0001f)
        {
            EndDash();
            return;
        }

        if (!OverlapsBarrier())
        {
            lastClearPosition = body.position;
        }

        float step = Mathf.Min(remaining, Time.fixedDeltaTime);
        body.linearVelocity = new Vector2(direction * speed * step / Time.fixedDeltaTime, 0f);
        remaining -= step;
    }

    public void EndDash()
    {
        if (!IsDashing)
        {
            return;
        }

        RestoreDashPhysics();
        IsDashing = false;

        if (Time.time >= shadowFormEndsAt)
        {
            EndShadowForm();
        }
    }

    public void Cancel()
    {
        if (IsDashing)
        {
            RestoreDashPhysics();
            IsDashing = false;
        }

        shadowFormActive = false;
        shadowFormEndsAt = 0f;
        remaining = 0f;
    }

    private void EndShadowForm()
    {
        if (!shadowFormActive)
        {
            return;
        }

        if (IsDashing)
        {
            RestoreDashPhysics();
            IsDashing = false;
        }

        shadowFormActive = false;
        shadowFormEndsAt = 0f;
        readyAt = Time.time + cooldown;
    }

    private void RestoreDashPhysics()
    {
        // Restore a clear position before making a partially traversed wall solid again.
        if (OverlapsBarrier())
        {
            body.position = lastClearPosition;
        }

        body.excludeLayers = originalExclusions;
        body.collisionDetectionMode = originalDetection;
        body.gravityScale = originalGravity;
        body.linearVelocity = Vector2.zero;
    }

    private bool OverlapsBarrier()
    {
        Vector2 center = body.position + (Vector2)transform.TransformVector(bodyCollider.offset);
        Vector3 scale = transform.lossyScale;
        Vector2 size = Vector2.Scale(bodyCollider.size, new Vector2(Mathf.Abs(scale.x), Mathf.Abs(scale.y)));
        return Physics2D.OverlapBox(center, size, body.rotation, barrierFilter, barrierHit) > 0;
    }

    private void OnDisable()
    {
        Cancel();
    }
}
