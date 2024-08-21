using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        var horizontal = Input.GetAxis("Horizontal");
        transform.position += new Vector3(horizontal * 0.06f, 0, 0);

    }
}
