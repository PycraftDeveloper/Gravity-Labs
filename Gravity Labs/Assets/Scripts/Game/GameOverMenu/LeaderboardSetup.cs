using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;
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

    public string EnglishSuccess;
    public string PolishSuccess;

    [Header("Player Leaderboard")]
    private TMP_Text CurrentPlayerNameText;

    private TMP_Text CurrentPlayerRankText;
    private TMP_Text CurrentPlayerScoreText;

    private List<GameObject> LeaderboardList = new List<GameObject>();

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

            RegistryInstance.CachedLeaderboardData.Add(new LeaderboardElement(element.Rank, element.Score, playerName));
        }

        RegistryInstance.CachedLeaderboardData.Sort((a, b) => a.Rank.CompareTo(b.Rank));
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
                Score.text = RegistryInstance.CachedLeaderboardData[i].Score.ToString();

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
                Score.text = RegistryInstance.CachedLeaderboardData[i].Score.ToString();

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
                Score.text = RegistryInstance.CachedLeaderboardData[i].Score.ToString();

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

        DisplayLeaderboard();

        UserNameEntryText.text = RegistryInstance.PlayerName;
    }

    private void Update()
    {
        float red = Mathf.PerlinNoise1D((Time.time * 0.75f));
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
        RegistryInstance.PlayerName = UserNameEntryText.text;

        await SubmitScore();

        await UpdateScores();

        DisplayLeaderboard();

        PlayerFeedbackText.text = "Done!\n(Your name will update when you change your high-score.)";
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