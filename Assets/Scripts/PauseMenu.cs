using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject overlay = null;
    [SerializeField] private GameObject pausePanel = null;
    [SerializeField] private GameObject instructionsPanel = null;
    [SerializeField] private GameObject resumeButton = null;
    [SerializeField] private GameObject backButton = null;
    [SerializeField] private Button musicToggleButton = null;
    [SerializeField] private Text musicToggleLabel = null;

    private bool paused;

    private void Awake()
    {
        if (musicToggleButton != null)
            musicToggleButton.onClick.AddListener(ToggleMusic);
        RefreshMusicButton();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    public void TogglePause()
    {
        if (paused)
            Resume();
        else
            Open();
    }

    public void Open()
    {
        if (paused)
        {
            return;
        }

        paused = true;
        Time.timeScale = 0f;
        overlay.SetActive(true);
        RefreshMusicButton();
        BackToPause();
    }

    public void Resume()
    {
        if (!paused)
        {
            return;
        }

        paused = false;
        Time.timeScale = 1f;
        if (overlay != null)
        {
            overlay.SetActive(false);
        }

        EventSystem.current?.SetSelectedGameObject(null);
    }

    public void ShowInstructions()
    {
        pausePanel.SetActive(false);
        instructionsPanel.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(backButton);
    }

    public void BackToPause()
    {
        instructionsPanel.SetActive(false);
        pausePanel.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(resumeButton);
    }

    public void ToggleMusic()
    {
        MusicManager manager = MusicManager.Instance;
        if (manager == null)
            return;

        manager.ToggleMusic();
        RefreshMusicButton();
    }

    private void RefreshMusicButton()
    {
        MusicManager manager = MusicManager.Instance;
        if (musicToggleButton != null)
            musicToggleButton.interactable = manager != null && manager.MusicAvailable;
        if (musicToggleLabel != null)
            musicToggleLabel.text = manager == null || !manager.MusicAvailable
                ? "Музика недоступна"
                : manager.MusicEnabled ? "Вимкнути музику" : "Увімкнути музику";
    }

    public void ReturnToMenu()
    {
        Resume();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    private void OnDisable()
    {
        Resume();
    }
}
