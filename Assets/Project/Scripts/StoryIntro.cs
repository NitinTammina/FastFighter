using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class StoryIntro : MonoBehaviour
{
    [SerializeField] private GameObject storyPanel;
    [SerializeField] private TextMeshProUGUI storyText;
    [SerializeField] private float charsPerSecond = 40f;
    [SerializeField, TextArea(3, 8)] private string[] pages;

    private int pageIndex;
    private float shown;
    private bool typing;

    void Start()
    {
        Time.timeScale = 0f;          // freeze the fight (players, timer)
        storyPanel.SetActive(true);
        ShowPage(0);
    }

    void Update()
    {
        if (!storyPanel.activeSelf) return;

        // typewriter effect (unscaled so it works while the game is frozen)
        if (typing)
        {
            shown += charsPerSecond * Time.unscaledDeltaTime;
            storyText.maxVisibleCharacters = Mathf.FloorToInt(shown);
            if (shown >= pages[pageIndex].Length) typing = false;
        }

        bool pressed = Keyboard.current.spaceKey.wasPressedThisFrame
                    || Keyboard.current.enterKey.wasPressedThisFrame;
        if (!pressed) return;

        if (typing)
        {
            // first press finishes the current page instantly
            storyText.maxVisibleCharacters = int.MaxValue;
            typing = false;
        }
        else if (pageIndex < pages.Length - 1)
        {
            ShowPage(pageIndex + 1);
        }
        else
        {
            EndStory();
        }
    }

    private void ShowPage(int index)
    {
        pageIndex = index;
        storyText.text = pages[index];
        storyText.maxVisibleCharacters = 0;
        shown = 0f;
        typing = true;
    }

    private void EndStory()
    {
        storyPanel.SetActive(false);
        Time.timeScale = 1f;          // fight begins, timer starts
    }
}
