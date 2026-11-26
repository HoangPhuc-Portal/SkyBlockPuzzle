using UnityEngine;

[CreateAssetMenu(menuName = "Block Blast/Ads Configuration")]
public sealed class AdsConfiguration : ScriptableObject
{
    [Header("LevelPlay Android mediation")]
    [Tooltip("Use the LevelPlay SDK's simulated ads in Unity Editor only. Does not enable test ads on Android.")]
    public bool simulateLevelPlayInEditor = true;
    [Tooltip("Development APKs are blocked by default. Enable only for devices already configured to receive test ads in the dashboards.")]
    public bool allowAndroidDevelopmentAdRequests;
    [Tooltip("Log ad lifecycle in Release for diagnosis. Disable after collecting Android logs. Does not enable test ads or bypass privacy.")]
    public bool enableDiagnostics;
    [Tooltip("Android app key from the LevelPlay dashboard. Not an AdMob App ID.")]
    public string androidLevelPlayAppKey = "";
    public string levelPlayBannerAdUnitId = "";
    public string levelPlayRewardedAdUnitId = "";
    [Tooltip("LevelPlay interstitial ad unit used by Game Over → Replay.")]
    public string levelPlayInterstitialAdUnitId = "";
    public string levelPlayRewardedPlacement = "";
    [Tooltip("Integration gate only. Does not represent user consent or replace a CMP.")]
    public bool levelPlayPrivacyIntegrationReady;
    public string mainMenuScene = "MainMenu";
    public static bool IsLevelPlayIdentifier(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.StartsWith("ca-app-pub-", System.StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        foreach (char c in value)
        {
            if (char.IsWhiteSpace(c) || c == '~' || c == '/')
            {
                return false;
            }
        }

        return true;
    }
}
