using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Leaderboards;
using UnityEditor.Rendering;
using UnityEngine;

public class LeaderboardManager : MonoBehaviour
{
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

            Debug.Log($"Signed in! PlayerID: {AuthenticationService.Instance.PlayerId}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"InitServices failed: {e}");
        }
    }

    private async Task SubmitScore(int score)
    {
        var metadata = new Dictionary<string, object>()
        {
            { "name", "Player123" }
        };

        await LeaderboardsService.Instance.AddPlayerScoreAsync(
            "grav_labs_max_dist", // your leaderboard ID
            score,
            new AddPlayerScoreOptions { Metadata = metadata }
        );
    }

    private async Task GetScores()
    {
        var scores = await LeaderboardsService.Instance
            .GetScoresAsync("grav_labs_max_dist",
            new GetScoresOptions { IncludeMetadata = true });

        foreach (var entry in scores.Results)
        {
            string playerName = "Unknown";

            if (!string.IsNullOrEmpty(entry.Metadata))
            {
                try
                {
                    var data = JsonUtility.FromJson<PlayerMetadata>(entry.Metadata);
                    playerName = data.name;
                }
                catch
                {
                    Debug.LogWarning("Failed to parse metadata");
                }
            }

            Debug.Log($"{entry.Rank}: {playerName} - {entry.Score}");
        }
    }

    private async void Start()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await InitServices();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            Debug.LogError("Still not signed in after init!");
            return;
        }

        await GetScores();
    }

    public async void Submit()
    {
        await SubmitScore(0);
    }
}

[System.Serializable]
public class PlayerMetadata
{
    public string name;
}