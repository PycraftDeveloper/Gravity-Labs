using UnityEngine;
using System.IO;
using System.Collections.Generic;

[System.Serializable]
public class GameData
{
    public string Language;
    public bool PhotosensitivityMode;
    public int Money;
    public bool DidPayToRemoveAds;
    public float Music_Volume;
    public float SFX_Volume;
    public int HighScore;
    public List<LeaderboardElement> CachedLeaderboardData;
    public bool NoticeShownToUsers;
    public float MaxDistance;

    public string SelectedTrail;
    public string SelectedSkin;
    public List<string> PurchasedItems;
    public string PlayerName = null;
    public string ObstacleMode;
}

public class SavedDataManager
{
    [Header("Setup")]
    public Registry RegistryInstance;

    // Used to save/load content from a save location - expand to save game progress.
    private string SaveFileLocation = Application.persistentDataPath;

    private string SaveFileName = "GameData.json";
    private string SavePath = "";

    public SavedDataManager()
    {
        SavePath = Path.Combine(SaveFileLocation, SaveFileName);
    }

    public void Load()
    {
        // Loads data from disk, or uses defaults if save not found.
        GameData LoadedData;
        if (File.Exists(SavePath))
        {
            string dataToLoad = "";
            using (FileStream stream = new FileStream(SavePath, FileMode.Open)) // Open file
            {
                using (StreamReader reader = new StreamReader(stream)) // Open stream
                {
                    dataToLoad = reader.ReadToEnd();
                }
            }
            LoadedData = JsonUtility.FromJson<GameData>(dataToLoad);
            RegistryInstance.Language = LoadedData.Language;
            RegistryInstance.PhotosensitivityMode = LoadedData.PhotosensitivityMode;
            RegistryInstance.Money = LoadedData.Money;
            RegistryInstance.DidPayToRemoveAds = LoadedData.DidPayToRemoveAds;
            RegistryInstance.Music_Volume = LoadedData.Music_Volume;
            RegistryInstance.SFX_Volume = LoadedData.SFX_Volume;
            RegistryInstance.HighScore = LoadedData.HighScore;
            RegistryInstance.CachedLeaderboardData = LoadedData.CachedLeaderboardData;
            RegistryInstance.NoticeShownToUsers = LoadedData.NoticeShownToUsers;
            RegistryInstance.MaxDistance = LoadedData.MaxDistance;
            RegistryInstance.SelectedTrail = LoadedData.SelectedTrail;
            RegistryInstance.SelectedSkin = LoadedData.SelectedSkin;
            RegistryInstance.PurchasedItems = LoadedData.PurchasedItems;
            RegistryInstance.PlayerName = LoadedData.PlayerName;
            RegistryInstance.ObstacleMode = LoadedData.ObstacleMode;
        }
    }

    public void Save()
    {
        // Saves data to disk.
        Directory.CreateDirectory(SaveFileLocation);

        GameData SavedData = new GameData();

        SavedData.Language = RegistryInstance.Language;
        SavedData.PhotosensitivityMode = RegistryInstance.PhotosensitivityMode;
        SavedData.Money = RegistryInstance.Money;
        SavedData.DidPayToRemoveAds = RegistryInstance.DidPayToRemoveAds;
        SavedData.Music_Volume = RegistryInstance.Music_Volume;
        SavedData.SFX_Volume = RegistryInstance.SFX_Volume;
        SavedData.HighScore = RegistryInstance.HighScore;
        SavedData.CachedLeaderboardData = RegistryInstance.CachedLeaderboardData;
        SavedData.NoticeShownToUsers = RegistryInstance.NoticeShownToUsers;
        SavedData.MaxDistance = RegistryInstance.MaxDistance;
        SavedData.SelectedSkin = RegistryInstance.SelectedSkin;
        SavedData.SelectedTrail = RegistryInstance.SelectedTrail;
        SavedData.PurchasedItems = RegistryInstance.PurchasedItems;
        SavedData.PlayerName = RegistryInstance.PlayerName;
        SavedData.ObstacleMode = RegistryInstance.ObstacleMode;

        string SerialisedGameData = JsonUtility.ToJson(SavedData, true);

        using (FileStream stream = new FileStream(SavePath, FileMode.Create)) // Open file
        {
            using (StreamWriter writer = new StreamWriter(stream)) // Open stream
            {
                writer.Write(SerialisedGameData);
            }
        }
    }
}