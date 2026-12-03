using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ChasmSpikesArt : MonoBehaviour
{
    [SerializeField] private Texture2D source = null;
    [SerializeField] private Rect normalizedCrop = new Rect(0f, 0f, 1f, 1f);

    private Sprite croppedSprite;

    private void Awake()
    {
        if (source == null)
        {
            return;
        }

        Rect crop = new Rect(
            normalizedCrop.x * source.width,
            normalizedCrop.y * source.height,
            normalizedCrop.width * source.width,
            normalizedCrop.height * source.height);
        croppedSprite = Sprite.Create(source, crop, new Vector2(0.5f, 0.5f), crop.width, 0, SpriteMeshType.FullRect);
        GetComponent<SpriteRenderer>().sprite = croppedSprite;
    }

    private void OnDestroy()
    {
        if (croppedSprite != null)
        {
            Destroy(croppedSprite);
        }
    }
}
