using UnityEngine;
using TMPro;

public class FinishTrigger : MonoBehaviour
{
    public timer2 timerScript; // timer2
    private PlayerMovement playerMovement; // PlayerMovement
    public LeaderboardData leaderboard; // LeaderboardData(try)
    public TMP_Text nameTextbox;
    public GameObject popup;

    void Start()
    {
        // import PlayerMovement and leaderboard
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        leaderboard = FindObjectOfType<LeaderboardData>(); //(try)
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // stoptime
            timerScript.StopTimer();

            // stop player moving
            playerMovement.StopMovement();//(try)

            //playerMovement.enabled = false; // (last time try)


            // Record the player's time in the leaderboard(try)
            int finalTimeInSeconds = Mathf.FloorToInt(timerScript.GetRemainingTime());
            leaderboard.AddScore(nameTextbox.text, finalTimeInSeconds);
            popup.SetActive(true);
        }
    }
}
