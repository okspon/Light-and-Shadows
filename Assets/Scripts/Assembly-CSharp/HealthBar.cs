using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Три іконки сердець")]
    public Image[] hearts;

    [Header("Спрайти повного та порожнього серця")]
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;

    public void UpdateHeartsUI(int currentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
            {
                hearts[i].enabled = true;
                hearts[i].sprite = i < currentHealth ? fullHeartSprite : emptyHeartSprite;
            }
        }
    }
}
