using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;
using Unity.VisualScripting;
using UnityEngine;

public class LeaderboardManager : MonoBehaviour
{
    [Header("Setup")]
    public Registry RegistryInstance;

    [Header("Leaderboard Entry")]
    public Transform LeaderboardContent;

    public GameObject LeaderboardRowPrefab;

    [Header("Change Username")]
    public TMP_InputField UserNameEntryText;

    public TMP_Text PlayerFeedbackText;
    public TextAsset TextFileOfNaughtyWords;

    public string EnglishSuccess;
    public string PolishSuccess;

    public string EnglishFail_BadLanguage;
    public string PolishFail_BadLanguage;

    public string EnglishFail_Unavailable;
    public string PolishFail_Unavailable;

    public string EnglishFail_Offline;
    public string PolishFail_Offline;

    public string EnglishFail_SameName;
    public string PolishFail_SameName;

    public string EnglishFail_NoNameSet;
    public string PolishFail_NoNameSet;

    public string EnglishFail_NoName;
    public string PolishFail_NoName;

    [Header("Player Leaderboard")]
    private TMP_Text CurrentPlayerNameText;

    private TMP_Text CurrentPlayerRankText;
    private TMP_Text CurrentPlayerScoreText;

    private List<GameObject> LeaderboardList = new List<GameObject>();

    private bool FreshLeaderboardData = false;

    private async Task InitServices()
    {
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                await UnityServices.InitializeAsync();
            }

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            if (RegistryInstance.PlayerName == null)
            {
                RegistryInstance.PlayerName = AuthenticationService.Instance.PlayerName;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"InitServices failed: {e}");
        }
    }

    private async Task SubmitScore()
    {
        if (string.IsNullOrEmpty(RegistryInstance.PlayerName))
        {
            if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
            {
                PlayerFeedbackText.text = EnglishFail_NoNameSet;
            }
            else
            {
                PlayerFeedbackText.text = PolishFail_NoNameSet;
            }

            return;
        }

        var metadata = new Dictionary<string, object>()
        {
            { "name", RegistryInstance.PlayerName }
        };

        await LeaderboardsService.Instance.AddPlayerScoreAsync(
            "grav_labs_max_dist",
            RegistryInstance.HighScore,
            new AddPlayerScoreOptions { Metadata = metadata }
        );
    }

    private async Task UpdateScores()
    {
        var d = await LeaderboardsService.Instance
            .GetScoresAsync("grav_labs_max_dist",
            new GetScoresOptions { IncludeMetadata = true });

        RegistryInstance.CachedLeaderboardData.Clear();
        foreach (var element in d.Results)
        {
            string playerName = "Unknown";

            if (!string.IsNullOrEmpty(element.Metadata))
            {
                try
                {
                    var data = JsonUtility.FromJson<PlayerMetadata>(element.Metadata);
                    playerName = data.name;
                }
                catch
                {
                    Debug.LogWarning("Failed to parse metadata");
                }
            }

            RegistryInstance.CachedLeaderboardData.Add(new LeaderboardElement(element.Rank + 1, element.Score, playerName));
        }

        RegistryInstance.CachedLeaderboardData.Sort((a, b) => a.Rank.CompareTo(b.Rank));

        FreshLeaderboardData = true;

        DisplayLeaderboard();
    }

    private void DisplayLeaderboard()
    {
        for (int i = 0; i < LeaderboardList.Count; i++)
        {
            Destroy(LeaderboardList[i]);
        }
        LeaderboardList.Clear();

        if (RegistryInstance.CachedLeaderboardData.Count < 10)
        {
            float yOffset = -25;
            for (int i = 0; i < RegistryInstance.CachedLeaderboardData.Count; i++)
            {
                GameObject LeaderboardRow = Instantiate(LeaderboardRowPrefab, LeaderboardContent);
                LeaderboardRow.transform.localPosition = new Vector3(0, yOffset, 0);
                yOffset -= 40;
                TMP_Text Rank = LeaderboardRow.transform.Find("Rank").GetComponent<TMP_Text>();
                Rank.text = RegistryInstance.CachedLeaderboardData[i].Rank.ToString();
                TMP_Text Name = LeaderboardRow.transform.Find("Name").GetComponent<TMP_Text>();
                Name.text = RegistryInstance.CachedLeaderboardData[i].Name;
                TMP_Text Score = LeaderboardRow.transform.Find("Score").GetComponent<TMP_Text>();
                Score.text = RegistryInstance.CachedLeaderboardData[i].Score.ToString("N0");

                LeaderboardList.Add(LeaderboardRow);
            }
        }
        else
        {
            float yOffset = -25;
            // Display Top 3:
            for (int i = 0; i < 3; i++)
            {
                GameObject LeaderboardRow = Instantiate(LeaderboardRowPrefab, LeaderboardContent);
                LeaderboardRow.transform.localPosition = new Vector3(0, yOffset, 0);
                yOffset -= 40;
                TMP_Text Rank = LeaderboardRow.transform.Find("Rank").GetComponent<TMP_Text>();
                Rank.text = RegistryInstance.CachedLeaderboardData[i].Rank.ToString();
                TMP_Text Name = LeaderboardRow.transform.Find("Name").GetComponent<TMP_Text>();
                Name.text = RegistryInstance.CachedLeaderboardData[i].Name;
                TMP_Text Score = LeaderboardRow.transform.Find("Score").GetComponent<TMP_Text>();
                Score.text = RegistryInstance.CachedLeaderboardData[i].Score.ToString("N0");

                if (RegistryInstance.CachedLeaderboardData[i].Name == RegistryInstance.PlayerName)
                {
                    CurrentPlayerNameText = Name;
                    CurrentPlayerRankText = Rank;
                    CurrentPlayerScoreText = Score;
                }

                LeaderboardList.Add(LeaderboardRow);
            }

            {
                GameObject LeaderboardRow = Instantiate(LeaderboardRowPrefab, LeaderboardContent);
                LeaderboardRow.transform.localPosition = new Vector3(0, yOffset, 0);
                yOffset -= 40;
                TMP_Text Rank = LeaderboardRow.transform.Find("Rank").GetComponent<TMP_Text>();
                Rank.text = "...";
                TMP_Text Name = LeaderboardRow.transform.Find("Name").GetComponent<TMP_Text>();
                Name.text = "...";
                TMP_Text Score = LeaderboardRow.transform.Find("Score").GetComponent<TMP_Text>();
                Score.text = "...";

                LeaderboardList.Add(LeaderboardRow);
            }

            int index = 0;
            for (int i = 0; i < RegistryInstance.CachedLeaderboardData.Count; i++)
            {
                if (RegistryInstance.CachedLeaderboardData[i].Name == RegistryInstance.PlayerName)
                {
                    index = i;
                    break;
                }
            }

            index = Mathf.Max(index - 3, 3);
            int max_index = Mathf.Min(index + 7, RegistryInstance.CachedLeaderboardData.Count);
            for (int i = index; i < max_index; i++)
            {
                GameObject LeaderboardRow = Instantiate(LeaderboardRowPrefab, LeaderboardContent);
                LeaderboardRow.transform.localPosition = new Vector3(0, yOffset, 0);
                yOffset -= 40;
                TMP_Text Rank = LeaderboardRow.transform.Find("Rank").GetComponent<TMP_Text>();
                Rank.text = RegistryInstance.CachedLeaderboardData[i].Rank.ToString();
                TMP_Text Name = LeaderboardRow.transform.Find("Name").GetComponent<TMP_Text>();
                Name.text = RegistryInstance.CachedLeaderboardData[i].Name;
                TMP_Text Score = LeaderboardRow.transform.Find("Score").GetComponent<TMP_Text>();
                Score.text = RegistryInstance.CachedLeaderboardData[i].Score.ToString("N0");

                if (i == index + 3 && !CurrentPlayerNameText)
                {
                    CurrentPlayerNameText = Name;
                    CurrentPlayerRankText = Rank;
                    CurrentPlayerScoreText = Score;
                }

                LeaderboardList.Add(LeaderboardRow);
            }
        }
    }

    private async void Start()
    {
        PlayerFeedbackText.text = " ";
        DisplayLeaderboard();

        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await InitServices();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            Debug.LogError("Still not signed in after init!");
            return;
        }

        await SubmitScore();

        await UpdateScores();

        UserNameEntryText.text = RegistryInstance.PlayerName;
    }

    private void Update()
    {
        float red = Mathf.PerlinNoise1D(Time.time * 0.75f);
        float green = Mathf.PerlinNoise1D((Time.time * 0.75f) + 100);
        float blue = Mathf.PerlinNoise1D((Time.time * 0.75f) + 200);

        float ColorOffset = Mathf.Min(red, green, blue) * 0.5f;
        red -= ColorOffset;
        green -= ColorOffset;
        blue -= ColorOffset;

        Color SelectionColor = new Color(
            red,
            green,
            blue,
            1.0f);

        if (CurrentPlayerNameText)
        {
            CurrentPlayerNameText.color = SelectionColor;
        }

        if (CurrentPlayerRankText)
        {
            CurrentPlayerRankText.color = SelectionColor;
        }

        if (CurrentPlayerScoreText)
        {
            CurrentPlayerScoreText.color = SelectionColor;
        }
    }

    public async void OnSubmitButtonClicked()
    {
        UserNameEntryText.text = UserNameEntryText.text.Trim();
        UserNameEntryText.text = Regex.Replace(UserNameEntryText.text, @"[^\u0000-\u007F]+", "");



        if (string.IsNullOrWhiteSpace(UserNameEntryText.text))
        {
            if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
            {
                PlayerFeedbackText.text = EnglishFail_NoName;
            }
            else
            {
                PlayerFeedbackText.text = PolishFail_NoName;
            }

            return;
        }

        if (UserNameEntryText.text == RegistryInstance.PlayerName)
        {
            if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
            {
                PlayerFeedbackText.text = EnglishFail_SameName;
            }
            else
            {
                PlayerFeedbackText.text = PolishFail_SameName;
            }

            return;
        }

        if (!FreshLeaderboardData)
        {
            if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
            {
                PlayerFeedbackText.text = EnglishFail_Offline;
            }
            else
            {
                PlayerFeedbackText.text = PolishFail_Offline;
            }

            return;
        }

        string LowercaseUserName = UserNameEntryText.text.ToLower();

        string[] LinesInNaughtyWords = TextFileOfNaughtyWords.text.Split('\n');

        foreach (string line in LinesInNaughtyWords)
        {
            if (LowercaseUserName.Contains(line))
            {
                if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
                {
                    PlayerFeedbackText.text = EnglishFail_BadLanguage;
                }
                else
                {
                    PlayerFeedbackText.text = PolishFail_BadLanguage;
                }

                return;
            }
        }

        foreach (LeaderboardElement element in RegistryInstance.CachedLeaderboardData)
        {
            if (element.Name.ToLower() == LowercaseUserName)
            {
                if (!FreshLeaderboardData)
                {
                    if (RegistryInstance.Language == Constants.LANGUAGE_ENGLISH)
                    {
                        PlayerFeedbackText.text = EnglishFail_Unavailable;
                    }
                    else
                    {
                        PlayerFeedbackText.text = PolishFail_Unavailable;
                    }

                    return;
                }
            }
        }

        RegistryInstance.PlayerName = UserNameEntryText.text;
        RegistryInstance.HighScore += 1;

        RegistryInstance.AudioManagerInstance.PlayClickSound();

        await SubmitScore();

        await UpdateScores();

        DisplayLeaderboard();

        PlayerFeedbackText.text = "Done!";
    }
}

[System.Serializable]
public class LeaderboardElement
{
    public long Rank;
    public double Score;
    public string Name;

    public LeaderboardElement(long newRank, double newScore, string newName)
    {
        Rank = newRank;
        Score = newScore;
        Name = newName;
    }
}

[System.Serializable]
public class PlayerMetadata
{
    public string name;
}