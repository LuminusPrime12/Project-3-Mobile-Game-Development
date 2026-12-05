using UnityEngine;

public class SaveManager : MonoBehaviour
{
    #region Singleton
    private static SaveManager _instance;

    public static SaveManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<SaveManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("SaveManager");
                    _instance = go.AddComponent<SaveManager>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        // Only ever allow one SaveManager
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject); // survives scene changes (MainMenu <-> GameLevel)
        Load();                        // grab the save file as soon as we exist
    }
    #endregion

    // The live copy of the save data everyone reads/changes
    public SaveData ActiveSaveData { get; private set; } = new SaveData();

    public void Save()
    {
        SaveSystem.SaveToFile(ActiveSaveData);
    }

    public void Load()
    {
        ActiveSaveData = SaveSystem.LoadFromFile();
    }

    public void ResetSave()
    {
        ActiveSaveData = new SaveData();
        Save();
    }
}