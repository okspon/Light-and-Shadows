using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class CrystalFollow : MonoBehaviour
{
    public Vector3 headOffset = new Vector3(0f, 0.5f, 0f);
    public GameObject warningText;

    private QuestManager progress;
    private Transform playerHead;
    private Rigidbody2D body;
    private Collider2D crystalCollider;
    private bool placed;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        crystalCollider = GetComponent<Collider2D>();
    }

    internal void Bind(QuestManager manager)
    {
        progress = manager;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (progress == null || placed)
        {
            return;
        }

        if (playerHead != null)
        {
            progress.TryPlace(this, other);
            return;
        }

        if (other.CompareTag("Player"))
        {
            Transform head = other.transform.Find("HeadPoint");
            if (head != null && progress.TryCarry(this, warningText))
            {
                playerHead = head;
                crystalCollider.isTrigger = true;
                body.bodyType = RigidbodyType2D.Kinematic;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (playerHead != null)
        {
            progress.TryPlace(this, other);
        }
    }

    private void FixedUpdate()
    {
        if (playerHead != null)
        {
            body.MovePosition(playerHead.position + headOffset);
        }
    }

internal void PlaceInSocket(Collider2D socket)
    {
        placed = true;
        playerHead = null;
        crystalCollider.enabled = false;
        SpriteRenderer crystalRenderer = GetComponent<SpriteRenderer>();
        if (crystalRenderer != null)
        {
            crystalRenderer.enabled = false;
        }

        socket.enabled = false;

        Transform socketTransform = socket.transform;
        body.position = socketTransform.position;
        transform.position = socketTransform.position;
        Transform glow = socketTransform.Find("GlowEffect");
        if (glow != null)
        {
            glow.gameObject.SetActive(true);
        }
    }
}
