using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    private const string MusicEnabledKey = "MusicEnabled";

    [Header("Композиції")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip levelMusic;
    [SerializeField] private AudioClip victoryMusic;

    [Header("Відтворення")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float spatialBlend = 0f;

    private AudioSource source;
    private bool musicEnabled;

    private static MusicManager instance;

    public static MusicManager Instance
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType<MusicManager>();
            return instance;
        }
    }
    public bool MusicAvailable => menuMusic != null || levelMusic != null || victoryMusic != null;
    public bool MusicEnabled => musicEnabled;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = spatialBlend;
        source.volume = volume;
        source.ignoreListenerPause = true;

        musicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) != 0;
        source.mute = !musicEnabled;
        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayForScene(scene.name);
    }

    private void PlayForScene(string sceneName)
    {
        AudioClip clip = GetClipForScene(sceneName);
        if (clip == null)
        {
            source.Stop();
            source.clip = null;
            return;
        }

        // Keep the current playback position across retries and scene loads
        // whenever the destination uses the same composition.
        if (source.clip == clip && source.isPlaying)
            return;

        source.clip = clip;
        source.loop = true;
        source.volume = volume;
        source.spatialBlend = spatialBlend;
        source.Play();
    }

    private AudioClip GetClipForScene(string sceneName)
    {
        if (sceneName == "Menu")
            return menuMusic != null ? menuMusic : levelMusic;
        if (sceneName == "VictoryScreen")
            return victoryMusic != null ? victoryMusic : levelMusic;
        return levelMusic;
    }

    public void ToggleMusic()
    {
        musicEnabled = !musicEnabled;
        if (source != null)
            source.mute = !musicEnabled;
        PlayerPrefs.SetInt(MusicEnabledKey, musicEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this)
            instance = null;
    }
}
