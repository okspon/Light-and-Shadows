using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [SerializeField] private Door exitDoor = null;

    private readonly HashSet<GameObject> freeSockets = new();
    private CrystalFollow carriedCrystal;
    private Coroutine warningRoutine;
    private GameObject currentWarning;
    private bool configured;

    public static QuestManager Instance { get; private set; }
    public int CurrentCount { get; private set; }
    public int RequiredCount { get; private set; }
    public bool ExitUnlocked => configured && CurrentCount == RequiredCount;

    public event Action<int, int> OnCountChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            foreach (CrystalFollow crystal in root.GetComponentsInChildren<CrystalFollow>())
            {
                if (crystal.isActiveAndEnabled)
                {
                    crystal.Bind(this);
                    RequiredCount++;
                }
            }

            foreach (Collider2D socket in root.GetComponentsInChildren<Collider2D>())
            {
                if (socket.enabled && socket.CompareTag("Socket"))
                {
                    freeSockets.Add(socket.gameObject);
                }
            }
        }

        configured = exitDoor != null && RequiredCount > 0 && freeSockets.Count >= RequiredCount;
        if (!configured)
        {
            Debug.LogError("Level needs an exit door, at least one crystal, and enough enabled sockets.", this);
        }

        OnCountChanged?.Invoke(CurrentCount, RequiredCount);
    }

    internal bool TryCarry(CrystalFollow crystal, GameObject warning)
    {
        if (carriedCrystal != null)
        {
            if (warning != null)
            {
                if (warningRoutine != null)
                {
                    StopCoroutine(warningRoutine);
                    currentWarning.SetActive(false);
                }

                currentWarning = warning;
                warningRoutine = StartCoroutine(ShowWarning(warning));
            }

            return false;
        }

        carriedCrystal = crystal;
        return true;
    }

    internal void TryPlace(CrystalFollow crystal, Collider2D socket)
    {
        if (!configured || carriedCrystal != crystal || !socket.enabled || !freeSockets.Remove(socket.gameObject))
        {
            return;
        }

        crystal.PlaceInSocket(socket);
        carriedCrystal = null;
        CurrentCount++;
        if (ExitUnlocked)
        {
            exitDoor.OpenDoor();
        }

        OnCountChanged?.Invoke(CurrentCount, RequiredCount);
    }

    private IEnumerator ShowWarning(GameObject warning)
    {
        warning.SetActive(true);
        yield return new WaitForSeconds(2f);
        warning.SetActive(false);
        warningRoutine = null;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
