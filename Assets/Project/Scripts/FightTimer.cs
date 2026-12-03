using UnityEngine;
using TMPro;

public class FightTimer : MonoBehaviour
{
    [SerializeField] private float fightDuration = 120f;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Health player1Health;
    [SerializeField] private Health player2Health;

    private float timeLeft;
    private bool running = true;

    void Start()
    {
        timeLeft = fightDuration;
        UpdateText();
    }

    void Update()
    {
        if (!running) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            running = false;
            UpdateText();
            TimeUp();
            return;
        }
        UpdateText();
    }

    private void UpdateText()
    {
        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.CeilToInt(timeLeft % 60f);

        // CeilToInt can give 60, so roll it over
        if (seconds == 60) { minutes++; seconds = 0; }

        timerText.text = minutes + ":" + seconds.ToString("00");
    }

    private void TimeUp()
    {
        float p1 = player1Health.CurrentHealth;
        float p2 = player2Health.CurrentHealth;

        if (p1 > p2) Debug.Log("Player 1 wins on time");
        else if (p2 > p1) Debug.Log("Player 2 wins on time");
        else Debug.Log("Draw");

        // later: disable controls, show a win screen
        player1Health.GetComponent<PlayerController>().enabled = false;
        player2Health.GetComponent<PlayerController>().enabled = false;
    }

    // call this if a player is defeated before time runs out
    public void StopTimer() { running = false; }
}
