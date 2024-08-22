using UnityEngine;
using UnityEngine.UI;

public class Baby : MonoBehaviour
{
    public GameObject popUpTextPrefab;  // Prefab for the pop-up text
    public float displayDuration = 2.0f;  // Duration to display the pop-up
    private bool isCaught = false;  // To prevent multiple triggers
    private GameObject currentPopUp;  // Reference to the currently active pop-up

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isCaught)
        {
            // Prevent multiple triggers
            isCaught = true;

            // Hide the Baby Panda immediately
            gameObject.SetActive(false);

            // Show pop-up text
            ShowPopUpText();

            // Destroy the Baby Panda after a short delay to allow the pop-up to display
            Destroy(gameObject, displayDuration);
        }
    }

    void ShowPopUpText()
    {
        if (popUpTextPrefab != null)
        {
            // Destroy the previous pop-up if it exists
            if (currentPopUp != null)
            {
                Destroy(currentPopUp);
            }

            // Instantiate the new pop-up text at the Baby Panda's position
            currentPopUp = Instantiate(popUpTextPrefab, transform.position, Quaternion.identity);

            // Set the text of the pop-up
            Text popUpTextComponent = currentPopUp.GetComponentInChildren<Text>();
            if (popUpTextComponent != null)
            {
                popUpTextComponent.text = "x1.5 time value!";
            }

            // Destroy the pop-up text after the display duration
            Destroy(currentPopUp, displayDuration);
        }
    }
}
