using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button musicButton = null;
    [SerializeField] private Text musicLabel = null;

    private void Start()
    {
        RefreshMusicLabel();
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ToggleMusic()
    {
        MusicManager.Instance?.ToggleMusic();
        RefreshMusicLabel();
    }

    private void RefreshMusicLabel()
    {
        if (musicButton == null || musicLabel == null)
        {
            return;
        }

        MusicManager audio = MusicManager.Instance;
        bool available = audio != null && audio.MusicAvailable;
        musicButton.interactable = available;
        musicLabel.text = !available ? "Музика: немає треку"
            : audio.MusicEnabled ? "Музика: увімкнено" : "Музика: вимкнено";
    }
}
