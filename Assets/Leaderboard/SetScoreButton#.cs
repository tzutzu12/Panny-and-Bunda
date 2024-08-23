using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SetScoreButton : MonoBehaviour
{
    public timer2 timerScript; // timer2
    public TMP_Text nameTextbox;
    public Button button;
    public LeaderboardData leaderboard; // LeaderboardData(try)
    // Start is called before the first frame update
    void Awake()
    {
        button.onClick.AddListener(SetScore);
        leaderboard = FindObjectOfType<LeaderboardData>(); //(try)
    }

    void SetScore()
    {
        int finalTimeInSeconds = Mathf.FloorToInt(timerScript.GetRemainingTime());
        leaderboard.AddScore(nameTextbox.text, finalTimeInSeconds);
    }
}
