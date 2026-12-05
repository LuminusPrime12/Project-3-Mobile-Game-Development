using System.IO;
using UnityEngine;

// static = never attached to anything, never created. Call it from anywhere: SaveSystem.SaveToFile(...)
public static class SaveSystem
{
    private const string FileName = "MechaRunSave";
    private const string Extension = ".json";

    private static string FilePath =>
        Path.Combine(Application.persistentDataPath, FileName + Extension);

    // Data -> text file
    public static void SaveToFile(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath, json);
        Debug.Log("SAVED to " + FilePath + "\n" + json);
    }

    // Text file -> Data
    public static SaveData LoadFromFile()
    {
        if (!SaveFileExists())
            CreateNewSaveFile();

        string json = File.ReadAllText(FilePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        return data ?? new SaveData(); // if the file was empty/broken, start fresh
    }

    public static bool SaveFileExists() => File.Exists(FilePath);

    public static void CreateNewSaveFile() => SaveToFile(new SaveData());

    public static void DeleteSaveFile()
    {
        if (SaveFileExists())
            File.Delete(FilePath);
    }
}