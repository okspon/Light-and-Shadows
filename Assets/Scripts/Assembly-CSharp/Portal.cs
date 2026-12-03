using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [SerializeField] private QuestManager progress = null;
    [SerializeField] private string nextSceneName = "";

    private bool loading;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (loading || progress == null || !progress.ExitUnlocked || !other.CompareTag("Player"))
        {
            return;
        }

        loading = true;
        SceneManager.LoadScene(nextSceneName);
    }
}
