using UnityEngine;
using TMPro;

public class FinishTrigger : MonoBehaviour
{
    public timer2 timerScript; // timer2
    private PlayerMovement playerMovement; // PlayerMovement
    
    public GameObject popup;

    void Start()
    {
        // import PlayerMovement and leaderboard
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        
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


            //Show popup
            popup.SetActive(true);
        }
    }
}
