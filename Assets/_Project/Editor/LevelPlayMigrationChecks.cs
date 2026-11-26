using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using BlockBlast.UI;

public static class LevelPlayMigrationChecks
{
    [MenuItem("Block Blast/Ads/Close simulated interstitial")]
    public static void CloseSimulatedInterstitial()
    {
        if (!EditorApplication.isPlaying)
        {
            Debug.Log("Start Play Mode first.");
            return;
        }

        CloseMock("InterstitialPrefab");
    }

    [MenuItem("Block Blast/Ads/Simulator controls")]
    public static void OpenControls() => EditorWindow.GetWindow<LevelPlaySimulatorControls>("Ad simulator");

    private static int stage;
    private static double next, deadline;
    private static bool background;
    private static BlockBlast.UI.GameOverController flow;

    [MenuItem("Block Blast/Tests/LevelPlay Editor gameplay flow")]
    public static void GameplayFlow()
    {
        Readiness();
        stage = 0;
        next = 0;
        deadline = EditorApplication.timeSinceStartup + 60;
        background = Application.runInBackground;
        Application.runInBackground = true;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    private static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next)
        {
            return;
        }

        try
        {
            if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup > deadline)
            {
                throw new Exception("Play Mode test timeout/stopped");
            }

            var ads = AdsManager.Instance;
            var gm = BlockBlast.Managers.GameManager.Instance;
            switch (stage++)
            {
                case 0:
                    UnityEngine.SceneManagement.SceneManager.LoadScene("GamePlay");
                    break;
                case 1:
                    if (ads.BannerVisible)
                    {
                        throw new Exception("Banner leaked into gameplay");
                    }

                    flow = UnityEngine.Object.FindFirstObjectByType<BlockBlast.UI.GameOverController>();
                    gm.ConfirmGameOver();
                    break;
                case 2:
                    var rewards = UnityEngine.Object.FindFirstObjectByType<BlockBlast.UI.RewardedGameplay>();
                    typeof(BlockBlast.UI.RewardedGameplay).GetMethod("WatchRevive", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(rewards, null);
                    if (!ads.IsShowing || !rewards.IsBusy)
                    {
                        throw new Exception("Continue did not show rewarded");
                    }

                    CloseMock("RewardedPrefab");
                    break;
                case 3:
                    if (ads.IsShowing || gm.IsGameOver || flow.IsPopupVisible)
                    {
                        throw new Exception("Closed-then-reward callback did not revive");
                    }

                    gm.ConfirmGameOver();
                    break;
                case 4:
                    flow.Replay();
                    if (!ads.IsShowing || !gm.IsGameOver)
                    {
                        throw new Exception("Replay did not wait for interstitial");
                    }

                    CloseMock("InterstitialPrefab");
                    break;
                case 5:
                    if (ads.IsShowing || gm.IsGameOver || gm.IsInputLocked || gm.CurrentScore != 0)
                    {
                        throw new Exception("Replay did not reset after interstitial");
                    }

                    UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
                    break;
                default:
                    if (!ads.BannerVisible)
                    {
                        throw new Exception("Banner not restored in menu");
                    }

                    Finish("PASS: LevelPlay SDK Editor simulation: menu banner, gameplay hides banner, Continue close-before-reward revives, Replay interstitial closes then resets, return menu restores banner.");
                    return;
            }

            next = EditorApplication.timeSinceStartup + 2;
        }
        catch (Exception e)
        {
            Finish("FAIL: " + e);
        }
    }

    private static void CloseMock(string typeName)
    {
        foreach (var behaviour in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (behaviour.GetType().Name == typeName)
            {
                behaviour.GetType().GetMethod("HideAd", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(behaviour, null);
                return;
            }
        }

        throw new Exception("Missing SDK simulator " + typeName);
    }

    private static void Finish(string result)
    {
        EditorApplication.update -= Tick;
        Application.runInBackground = background;
        Directory.CreateDirectory("docs/ads");
        File.WriteAllText("docs/ads/levelplay-editor-flow.txt", result);
        if (result.StartsWith("PASS"))
        {
            Debug.Log(result);
        }
        else
        {
            Debug.LogError(result);
        }
    }

    [MenuItem("Block Blast/Tests/LevelPlay Editor readiness")]
    public static void Readiness()
    {
        if (!EditorApplication.isPlaying)
        {
            throw new Exception("Start Play Mode from MainMenu first.");
        }

        Application.runInBackground = true;
        var ads = AdsManager.Instance;
        if (ads != null)
        {
            foreach (var name in new[]
            {
                "bannerLoaded",
                "bannerLoading",
                "bannerFailures",
                "menuLeaving",
                "privacyShowing",
                "showing",
                "bannerWidth",
                "bannerScreenHeight"
            }

            )
            {
                Debug.Log(name + "=" +
                    typeof(AdsManager).GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(ads));
            }

            Debug.Log("Banner creations=" + ads.BannerCreations + "; Screen=" + Screen.width + "x" + Screen.height);
        }

        if (ads == null || !ads.IsInitialized || !ads.BannerVisible || !ads.IsRewardedReady || !ads.IsInterstitialReady)
        {
            throw new Exception("LevelPlay simulation not ready: " +
                (ads == null ?
                "no manager" :
                ads.Status + "; banner=" + ads.BannerVisible + "; reward=" + ads.IsRewardedReady + "; interstitial=" +
                ads.IsInterstitialReady));
        }

        Debug.Log("PASS: Editor LevelPlay initialized; MainMenu banner visible; rewarded and interstitial ready (SDK simulation only).");
    }

    [MenuItem("Block Blast/Tests/LevelPlay reward lifecycle")]
    public static void Run()
    {
        int passed = 0;
        void Check(bool ok, string message)
        {
            if (!ok)
            {
                throw new Exception(message);
            }

            passed++;
        }

        int rewards = 0, closes = 0;
        var before = new RewardedRequest(r =>
        {
            if (r == RewardResult.Earned)
            {
                rewards++;
            }
        }, () => closes++);
        before.Earn();
        before.Close();
        before.Close();
        before.Earn();
        Check(rewards == 1, "reward before close / duplicates");
        rewards = closes = 0;
        var after = new RewardedRequest(r =>
        {
            if (r == RewardResult.Earned)
            {
                rewards++;
            }
        }, () => closes++);
        after.NotifyDisplayClosed();
        after.NotifyDisplayClosed();
        Check(closes == 1 && rewards == 0, "close releases UI without reward");
        after.Earn();
        after.Close();
        after.Close();
        Check(rewards == 1, "late reward delivered exactly once");
        rewards = 0;
        var stale = new RewardedRequest(r => rewards++, () => closes++);
        stale.NotifyDisplayClosed();
        stale.CancelRecipient();
        stale.Earn();
        stale.Close();
        Check(rewards == 0, "reset/scene cancellation ignores late reward");
        RewardResult result = RewardResult.Earned;
        var failed = new RewardedRequest(r => result = r);
        failed.Fail();
        failed.Earn();
        failed.Close();
        Check(result == RewardResult.Failed, "failure cannot become reward");
        var config = Resources.Load<AdsConfiguration>("AdsConfiguration");
        Check(config != null, "configuration resource exists");
        Check(!config.levelPlayPrivacyIntegrationReady, "privacy remains gated for unconfigured account");
        var report = "PASS: " + passed + " LevelPlay request/config checks. No SDK requests or ads were made.";
        Directory.CreateDirectory("Temp/LevelPlayMigration");
        File.WriteAllText("Temp/LevelPlayMigration/request-checks.txt", report);
        Debug.Log(report);
    }
}

// SDK mock uses IMGUI coordinates that can be difficult to click in Device Simulator.
// Keep a separate Editor control; this file and reflection are excluded from Android builds.
public sealed class LevelPlaySimulatorControls : EditorWindow
{
    private void OnGUI()
    {
        EditorGUILayout.HelpBox("Unity Editor simulated interstitial only. Close resumes the existing Replay callback.", MessageType.Info);
        using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
        {
            if (GUILayout.Button("Close simulated interstitial", GUILayout.Height(44)))
            {
                LevelPlayMigrationChecks.CloseSimulatedInterstitial();
            }
        }
    }
}
