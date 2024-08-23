using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class timer2 : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;

    private bool isRunning = true; //controlling the time

    // Update is called once per frame
    void Update()
    {
        if (isRunning && remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }

        else if (remainingTime <= 0)
        {
            remainingTime = 0;
            timerText.color = Color.red;
        }
  
        float minutes = Mathf.FloorToInt(remainingTime / 60);
        float seconds = Mathf.FloorToInt(remainingTime % 60);
        float milliseconds = Mathf.FloorToInt((remainingTime % 1) * 100); ;

        timerText.text = string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);

    }


    // stop timing
    public void StopTimer()
    {
        isRunning = false;
    }


    //method to add time when collecting items
    public void AddTime(float timeToAdd)
    {
        remainingTime += timeToAdd;
    }


    // Method to get remaining time(try &exit script)
    public float GetRemainingTime()
    {
        return remainingTime;
    }

}