using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private StringVariable playerName;
    [SerializeField] private IntVariable playerLevel;
    [SerializeField] private FloatVariable masterVolume;
    [SerializeField] private BoolVariable muted;
    [SerializeField] private GameEvent dataLoaded;
    [SerializeField] private string fileName = "save.json";
    private string SavePath => Path.Combine(Application.persistentDataPath, fileName);

    public void Save()
    {
        SaveData data = new SaveData
        {
            playerName = playerName.Value,
            playerLevel = playerLevel.Value,
            masterVolume = masterVolume.Value,
            muted = muted.Value
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log("Saved data to " + SavePath);
    }

    private void Start()
    {
        Load();
    }

    public void Load()
    {
        SaveData data = null;
        if (File.Exists(SavePath))
        {
            try
            {
                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            }
            catch(System.ArgumentException)
            {
                Debug.LogWarning("Save file cound not be read.  Using default values.");
            }   
        }
        if (data == null) data = new SaveData();

        playerName.Value = data.playerName;
        playerLevel.Value = data.playerLevel;
        masterVolume.Value = data.masterVolume;
        muted.Value = data.muted;
        dataLoaded.Raise();
    }
}
