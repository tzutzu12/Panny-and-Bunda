using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestLeaderboard : MonoBehaviour
{
    
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(SaveSystem.LoadScore());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)
        {
            SaveSystem.SaveScore(Random.RandomRange(0, 100));
        }
    }
}
