using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectItem : MonoBehaviour
{
    public AudioClip collectSound;  // Reference to the sound effect for collecting an item
    private AudioSource audioSource;

    public TMP_Text CollectionText; // Reference to the UI Text
    public int timeToAdd;       // Time to add (3 for leaves, 5 for bamboo)
    public float valueMultiplier = 1.0f; // Multiplier for the time value (default is 1x)
    private float displayDuration = 0.5f; // How long to display the text
    private float displayTimer;
    bool isActive = true;

    private timer2 timer;           // Reference to the timer2 script

    private void Start()
    {
        // Initialize the AudioSource component
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;  // Ensure the sound doesn't play immediately

        CollectionText.text = ""; // Ensure the text is initially empty

        timer = FindObjectOfType<timer2>(); // Find the timer2 script in the scene
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && isActive)
        {
            // Play the collect sound
            if (collectSound != null)
            {
                audioSource.PlayOneShot(collectSound);
            }

            // Display the correct message based on the item
            CollectionText.text = "+" + timeToAdd + " seconds";
            displayTimer = displayDuration; // Start the display timer
            isActive = false;

            // Disable the sprite renderer to "hide" the item
            GetComponent<SpriteRenderer>().enabled = false;

            // Add time to the timer
            if (timer != null)
            {
                timer.AddTime(timeToAdd);
            }
        }
    }

    private void Update()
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
