using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LeaderboardData : MonoBehaviour
{
    public TMP_Text text;

    //Scores are in order from high to low
    public List<int> scores = new List<int>();

    public void AddScore(int score)
    {
        //Loop through all scores
        for (int i = 0; i < scores.Count; i++)
        {
            //If our newest score is higher
            if (scores[i] < score)
            {
                //Add score in that part of the list
                scores.Insert(i, score);

                //Stop the script
                UpdateText();
                return;
            }

         
        }
        //Otherwise add score at the bottom of the list
        scores.Add(score);
        UpdateText();
    }

    //Just for testing
    public void AddRandomScore()
    {
        AddScore(Random.Range(0, 100));
    }

    //Remove all scores
    public void ClearScores()
    {
        scores.Clear();
    }

    public void UpdateText()
    {
        //Clear the text
        text.text = "";

        //List all the scores
        foreach(int score in scores)
        {
            text.text += score.ToString() + "<br>";
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        scores = SaveSystem.LoadScore();
        UpdateText();
    }

    // Called when the application is closed (or play mode is exited in the editor)
    private void OnApplicationQuit()
    {
        //Unity gets mad if you save an empty list, so do this if that happens
        if(scores.Count == 0)
        {
            scores.Add(0);
        }

        //Save the list of scores
        SaveSystem.SaveScore(scores);
    }
}
