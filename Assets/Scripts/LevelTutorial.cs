using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelTutorial : MonoBehaviour
{
    [Serializable]
    private struct Hint
    {
        public float startX;
        public string message;
    }

    [SerializeField] private Transform player = null;
    [SerializeField] private Text label = null;
    [SerializeField] private Hint[] hints = Array.Empty<Hint>();

    private int currentHint = -1;

    private void Update()
    {
        if (player == null || label == null || hints.Length == 0)
        {
            return;
        }

        int index = 0;
        while (index + 1 < hints.Length && player.position.x >= hints[index + 1].startX)
        {
            index++;
        }

        if (index != currentHint)
        {
            currentHint = index;
            label.text = hints[index].message;
        }
    }
}
