using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class Record
{
    public float playTime;

    public Record(float playTime)
    {
        this.playTime = playTime;
    }
}

[Serializable]
public class RecordList
{
    public List<Record> records = new List<Record>();
}

public class RecordManager : MonoBehaviour
{
    public Text recordsText;
    private RecordList recordList = new RecordList();

    private void Start()
    {
        LoadRecords();
    }

    public void AddRecord(float playTime)
    {
        Record newRecord = new Record(playTime);
        recordList.records.Add(newRecord);
        SaveRecords();
    }

    private void SaveRecords()
    {
        string json = JsonUtility.ToJson(recordList);
        string path = Path.Combine(Application.persistentDataPath, "records.json");
        File.WriteAllText(path, json);
        Debug.Log("Records saved to " + path);
    }

    private void LoadRecords()
    {
        string path = Path.Combine(Application.persistentDataPath, "records.json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            recordList = JsonUtility.FromJson<RecordList>(json);
            DisplayRecords();
            Debug.Log("Records loaded from " + path);
        }
        else
        {
            Debug.Log("Save file not found at " + path);
        }
    }

    private void DisplayRecords()
    {
        recordsText.text = "";
        foreach (Record record in recordList.records)
        {
            recordsText.text += $"Time: {record.playTime} seconds\n";
        }
    }
}
