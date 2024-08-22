using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public timer2 timerScript; // timer2
    private PlayerMovement playerMovement; // PlayerMovement

    void Start()
    {
        // import PlayerMovement
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // stoptime
            timerScript.StopTimer();

            // stopplaymoving
            playerMovement.enabled = false; // stopmovements script
        }
    }
}
