using UnityEngine;
using UnityEngine.UI;
using TMPro;



public class CollectItem : MonoBehaviour
{
    public TMP_Text CollectionText; // Reference to the UI Text
    public int timeToAdd;       // Time to add (3 for leaves, 5 for bamboo)
    public float valueMultiplier = 1.0f; // Multiplier for the time value (default is 1x)
    private float displayDuration = 0.5f; // How long to display the text
    private float displayTimer;
    bool isActive = true;


    private timer2 timer;           // (ru-trying)Reference to the timer2 script


    void Start()
    {
        CollectionText.text = ""; // Ensure the text is initially empty

        timer = FindObjectOfType<timer2>(); // (ru-trying)Find the timer2 script in the scene

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && isActive)
        {
            // Calculate the final time value with the multiplier
            float finalTimeValue = timeToAdd * valueMultiplier;

            // Display the correct message based on the item
            CollectionText.text = "+" + timeToAdd + " seconds";
            displayTimer = displayDuration; // Start the display timer
            isActive = false;
            GetComponent<SpriteRenderer>().enabled = false;

           //add timer + seconds

            // Add time to the timer(ru-trying)
            if (timer != null)
            {
                timer.AddTime(timeToAdd);
            }

            
        }
    }

    void Update()
    {
        // Reduce the display timer
        if (displayTimer > 0)
        {
            
            displayTimer -= Time.deltaTime;
            if (displayTimer <= 0)
            {
                CollectionText.text = ""; // Clear the text after the duration

                // Destroy the item after collection
                Destroy(gameObject);
            }
        }
    }
}
