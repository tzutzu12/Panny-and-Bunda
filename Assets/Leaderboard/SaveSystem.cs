using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem
{
    public static void SaveScore(List<Score> scores)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/player.score";
        FileStream stream = new FileStream(path, FileMode.OpenOrCreate);

        formatter.Serialize(stream, scores);
        stream.Close();
    }

    public static List<Score> LoadScore()
    {
        string path = Application.persistentDataPath + "/player.score";
        if(File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            List<Score> data = formatter.Deserialize(stream) as List<Score>;

            stream.Close();
            return data;
        }
        else
        {
            Debug.Log("No save file found");
            return new List<Score>();
        }
    }
    
}
