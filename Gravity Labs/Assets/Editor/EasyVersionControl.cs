using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class AutoIncrementVersion : IPostprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        string version = PlayerSettings.bundleVersion;   // e.g. "1.4.2"
        Debug.Log("Current version: " + version);

        string newVersion = IncrementMinor(version);

        PlayerSettings.bundleVersion = newVersion;
        Debug.Log("Updated version: " + newVersion);

        // If you also want to increment Android versionCode or iOS build number:
        PlayerSettings.Android.bundleVersionCode++;
    }

    private string IncrementMinor(string version)
    {
        string[] parts = version.Split('.');

        // Ensure we have x.y.z
        while (parts.Length < 3)
        {
            System.Array.Resize(ref parts, 3);
            parts[parts.Length - 1] = "0";
        }

        int x = int.Parse(parts[0]);
        int y = int.Parse(parts[1]);
        int z = int.Parse(parts[2]);

        y++;      // increment the middle number
        z = 0;    // reset patch version (optional but common)

        return $"{x}.{y}.{z}";
    }
}