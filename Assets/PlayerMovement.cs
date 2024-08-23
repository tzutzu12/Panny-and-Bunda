using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    private bool canMove = true; //controlling the player movement



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (canMove)
        {
            movement.x = Input.GetAxis("Horizontal");
            movement.y = Input.GetAxis("Vertical");
        }
        else
        {
            movement = Vector2.zero; // stop the playermovement
        }
    }

    void FixedUpdate()
    {
        rb.velocity = movement * moveSpeed;
        //rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    //stop player movement
    public void StopMovement()
    {
        canMove = false;
    }

    public void AllowMovement()
    {
        canMove = true;
    }
}

