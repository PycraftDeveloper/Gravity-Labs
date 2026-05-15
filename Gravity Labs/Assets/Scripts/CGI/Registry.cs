using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Registry", menuName = "Scriptable Objects/Registry")]
public class Registry : ScriptableObject
{
    [HideInInspector] public MenuManager MenuManagerInstance;
    public string Language = Constants.LANGUAGE_ENGLISH;
    public bool PhotosensitivityMode = true;
    public int Money = 0;
    public int MoneyEarned = 0;
    public bool DidPayToRemoveAds = false;
    public bool LoadedSave = false;
    [Range(0.0f, 1.0f)] public float Music_Volume = 0.75f;
    [Range(0.0f, 1.0f)] public float SFX_Volume = 0.75f;
    public int HighScore = 0;
    public List<LeaderboardElement> CachedLeaderboardData;
    public string PlayerName = null;
    [HideInInspector] public PlayerManager PlayerManagerInstance = null;
    public bool NoticeShownToUsers = false;
    [HideInInspector] public float MaxDistance = 0;
    [HideInInspector] public string ObstacleMode = Constants.NO_OVERRIDE;
    public List<string> PurchasedItems = new List<string>() { Constants.SHOP_RED_SKIN };
    public string SelectedTrail = Constants.SHOP_NO_TRAIL;
    public string SelectedSkin = Constants.SHOP_RED_SKIN;

    [HideInInspector] public AudioManager AudioManagerInstance;
    public bool AdsDisplaying = false;
    public int CurrentHighScore = 0;
}