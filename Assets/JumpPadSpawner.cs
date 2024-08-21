using UnityEngine;

public class JumpPadSpawner : MonoBehaviour
{
    public GameObject jumpPadPrefab;
    public float spawnTime = 2;
    private float timer = 0;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnTime)
        {
            Instantiate(jumpPadPrefab, transform.position, transform.rotation);
            timer = 0;
        }
    }
}
