using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class LeaderboardData : MonoBehaviour
{
    public TMP_Text text;
    public TMP_Text nameText;
    public int listMaxAmountOfScores;

    //Scores are in order from high to low
    public List<Score> scores = new List<Score>();

    public void AddScore(string name, int score)
    {
        //Loop through all scores
        for (int i = 0; i < scores.Count; i++)
        {
            //If our newest score is higher
            if (scores[i].score < score)
            {
                //Add score in that part of the list
                scores.Insert(i, new Score(name, score));

                //Stop the script
                UpdateText();
                return;
            }

         
        }
        //Otherwise add score at the bottom of the list
        scores.Add(new Score(name, score));
        UpdateText();
    }

    //Just for testing
    public void AddRandomScore()
    {
        string name = nameText.text;
        AddScore(name, UnityEngine.Random.Range(0, 100));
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
        int count = 0;
        foreach(Score score in scores)
        {
            count++;
            text.text += score.name + " " + score.score.ToString() + "<br>";

            if(count == listMaxAmountOfScores)
                break;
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
            scores.Add(new Score("", 0));
        }

        //Save the list of scores
        SaveSystem.SaveScore(scores);
    }
}

[Serializable]
public struct Score
{
    public string name { get; set; }
    public int score { get; set; }

    public Score(string name, int score)
    {
        this.name = name;
        this.score = score;
    }


}