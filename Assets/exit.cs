using UnityEngine;
using TMPro;

public class FinishTrigger : MonoBehaviour
{
    public timer2 timerScript; // timer2
    private PlayerMovement playerMovement; // PlayerMovement
    public LeaderboardData leaderboard; // LeaderboardData
    public TMP_Text nameTextbox; // (try)


    void Start()
    {
        // import PlayerMovement and leaderboard
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        leaderboard = FindObjectOfType<LeaderboardData>(); 
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // stoptime
            timerScript.StopTimer();

            // stop player moving
            playerMovement.StopMovement();

            //playerMovement.enabled = false; // (day2 try)


            // Record the player's time in the leaderboard(&timer2 script)
            int finalTimeInSeconds = Mathf.FloorToInt(timerScript.GetRemainingTime());
            leaderboard.AddScore(nameTextbox.text, finalTimeInSeconds);

        }
    }
}
