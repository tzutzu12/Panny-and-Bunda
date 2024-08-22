using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class timer2 : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;



    // Update is called once per frame
    void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }

        else if (remainingTime <= 0)
        {
            remainingTime = 0;
            timerText.color = Color.red;
        }

        remainingTime -= Time.deltaTime;
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

    }

    //method to add time when collecting items(trying)
    public void AddTime(float timeToAdd)
    {
        remainingTime += timeToAdd;
    }

}