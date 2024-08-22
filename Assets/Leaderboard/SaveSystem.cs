using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem
{
    public static void SaveScore(int score)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/player.score";
        FileStream stream = new FileStream(path, FileMode.Create);

        formatter.Serialize(stream, score);
        stream.Close();
    }

    public static int LoadScore()
    {
        string path = Application.persistentDataPath + "/player.score";
        if(File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            int? data = formatter.Deserialize(stream) as int?;

            stream.Close();
            return data ?? 0;
        }
        else
        {
            Debug.Log("No save file found");
            return 0;
        }
    }
    
}
