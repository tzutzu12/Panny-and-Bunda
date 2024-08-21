using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectItem : MonoBehaviour
{
    public TMP_Text CollectionText; // Reference to the UI Text
    public int timeToAdd;       // Time to add (3 for leaves, 5 for bamboo)
    private float displayDuration = 2f; // How long to display the text
    private float displayTimer;

    void Start()
    {
        CollectionText.text = ""; // Ensure the text is initially empty
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Display the correct message based on the item
            CollectionText.text = "+" + timeToAdd + " seconds";
            displayTimer = displayDuration; // Start the display timer

            // Destroy the item after collection
            Destroy(gameObject);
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
            }
        }
    }
}
