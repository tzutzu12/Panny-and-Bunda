using UnityEngine;
using UnityEngine.UI;
using System.Collections;  // Add this to use IEnumerator and coroutines

public class PandaText : MonoBehaviour
{
    public Text uiText;  // Reference to the UI Text component
    public float displayDuration = 2.0f;  // Duration to display the text

    private void Start()
    {
        // Ensure the text is initially invisible
        uiText.enabled = false;
    }

    public void ShowMessage(string message)
    {
        // Set the text message and make it visible
        uiText.text = message;
        uiText.enabled = true;

        // Start a coroutine to hide the text after the display duration
        StartCoroutine(HideTextAfterDelay());
    }

    private IEnumerator HideTextAfterDelay()
    {
        // Wait for the specified duration
        yield return new WaitForSeconds(displayDuration);

        // Hide the text
        uiText.enabled = false;
    }
}
