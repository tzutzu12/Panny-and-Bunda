using UnityEngine;

public class JumpPad : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        var otherGameObject = collision.gameObject;
        var otherRigidBody = otherGameObject.GetComponent<Rigidbody2D>();
        otherRigidBody.AddForce(Vector2.up * 500);
    }

    // Update is called once per frame
    void Update()
    {
        var speed = 3;
        transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
    }
}
