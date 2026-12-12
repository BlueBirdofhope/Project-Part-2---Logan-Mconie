using System.IO;
using UnityEngine;

[System.Serializable]
public sealed class GameSaveData
{
    public int highScore;

    private static string SavePath => Path.Combine(Application.persistentDataPath, "pacman-ai-save.json");

    public static GameSaveData Load()
    {
        if (!File.Exists(SavePath))
            return new GameSaveData();

        try
        {
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(SavePath));
            return data ?? new GameSaveData();
        }
        catch (System.Exception exception)
        {
            Debug.LogError("Could not load save data: " + exception.Message);
            return new GameSaveData();
        }
    }

    public void Save()
    {
        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(this, true));
        }
        catch (System.Exception exception)
        {
            Debug.LogError("Could not save game data: " + exception.Message);
        }
    }
}
