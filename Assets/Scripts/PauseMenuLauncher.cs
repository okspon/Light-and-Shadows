using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PauseMenuLauncher : MonoBehaviour
{
    [SerializeField] private PauseMenu pauseMenuPrefab = null;

    private PauseMenu menu;

    private void Awake()
    {
        // Place the overlay above the HUD and the level's tutorial text.
        Canvas canvas = GetComponentInParent<Canvas>().rootCanvas;
        menu = Instantiate(pauseMenuPrefab, canvas.transform, false);
        GetComponent<Button>().onClick.AddListener(menu.Open);
    }

    private void OnDestroy()
    {
        if (menu != null)
        {
            Destroy(menu.gameObject);
        }
    }
}
