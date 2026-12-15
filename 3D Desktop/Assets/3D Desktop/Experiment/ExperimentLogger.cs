using System.IO;
using System.Text;
using NUnit.Framework.Constraints;
using UnityEditor;
using UnityEngine;

public class ExperimentLogger
{
    private static string reportDirectoryName = "GameData";
    private static string reportFileName = "participant_log.csv";

    private static string GetFilePath()
    {
        return Path.Combine(Application.persistentDataPath, reportDirectoryName, reportFileName);
    }

    public static void AppendToCSV(string[] rowData)
    {
        string filePath = GetFilePath();
        Debug.Log(filePath);

        string directoryPath = Path.GetDirectoryName(filePath);
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        bool exists = File.Exists(filePath);

        using (StreamWriter writer = new StreamWriter(filePath, append: true, Encoding.UTF8))
        {
            if(!exists)
            {
                writer.WriteLine("participant_id,condition,task,time_s");
            }

            for (int i = 0; i < rowData.Length; i++)
            {
                if (rowData[i].Contains(",") || rowData[i].Contains("\""))
                {
                    rowData[i] = $"\"{rowData[i].Replace("\"", "\"\"")}\"";
                }
            }

            string line = string.Join(",", rowData);
            writer.WriteLine(line);
            Debug.Log("Time Logged");
        }
    }
}
