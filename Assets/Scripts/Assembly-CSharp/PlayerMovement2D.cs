using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
	[Header("Настройки")]
	public float speed = 5f;

	public float jumpForce = 10f;

	[Header("Земля (Ground Check)")]
	public Transform groundCheck;

	public float checkRadius = 0.2f;

	public LayerMask groundLayer;

	private Rigidbody2D rb;
	private PlayerRespawn playerRespawn;
	private ShadowDash shadowDash;

	private float moveInput;

	private void Start()
	{
		rb = GetComponent<Rigidbody2D>();
		playerRespawn = GetComponent<PlayerRespawn>();
		shadowDash = GetComponent<ShadowDash>();
	}

	private void Update()
	{
		if (Time.timeScale == 0f ||
			(playerRespawn != null && playerRespawn.IsKnockedBack) ||
			(shadowDash != null && shadowDash.IsDashing))
		{
			return;
		}

		moveInput = Input.GetAxis("Horizontal");
		Vector3 localScale = base.transform.localScale;
		if (moveInput > 0f)
		{
			localScale.x = Mathf.Abs(localScale.x);
			base.transform.localScale = localScale;
		}
		else if (moveInput < 0f)
		{
			localScale.x = 0f - Mathf.Abs(localScale.x);
			base.transform.localScale = localScale;
		}
		if (shadowDash != null && Input.GetKeyDown(KeyCode.LeftShift) && shadowDash.TryStart(localScale.x))
		{
			return;
		}

		rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
		if (Input.GetButtonDown("Jump") && HasGroundContact())
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
		}
	}

	internal bool HasGroundContact()
	{
		return Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer) != null;
	}

	private void OnDrawGizmosSelected()
	{
		if (groundCheck != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
		}
	}
}
