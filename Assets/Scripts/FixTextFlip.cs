using UnityEngine;

public class FixTextFlip : MonoBehaviour
{
    private void LateUpdate()
    {
        Vector3 scale = transform.localScale;
        // якщо персонаж розвернувс€ (lossyScale.x < 0), робимо localScale.x в≥д'Їмним, 
        // щоб м≥нус на м≥нус дав плюс ≥ текст залишавс€ читабельним
        if ((transform.parent != null && transform.parent.lossyScale.x < 0 && scale.x > 0) ||
            (transform.parent != null && transform.parent.lossyScale.x > 0 && scale.x < 0))
        {
            scale.x = -scale.x;
            transform.localScale = scale;
        }
    }
}