using UnityEngine;

namespace BlockBlast.UI.FTUE
{
    public enum TutorialStage
    {
        NotStarted = 0,
        Welcome = 1,
        PlaySpotlight = 2,
        MainMenuComplete = 3,
        Skipped = 4,
        AllComplete = 5,
        GameplayRules = 6,
        PreparingTutorialBlocks = 7,
        AutoDragDemo = 8,
        PlayerTurn = 9,
        GameplayTutorialCompleted = 10,
        FirstLineClearCelebrated = 11
    }

    public static class TutorialProgress
    {
        public const string VersionKey = "FTUE.Version";
        public const string StageKey = "FTUE.Stage";
        public const int Version = 2;
        private const string HighScoreKey = "BlockBlast_HighScore";

#if UNITY_EDITOR
        private static TutorialStage editorStage;

        // Also runs when entering Play Mode with Domain Reload disabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetEditorProgress()
        {
            editorStage = TutorialStage.NotStarted;
        }
#endif

        public static TutorialStage Load()
        {
#if UNITY_EDITOR
            return editorStage;
#else
            if (PlayerPrefs.HasKey(StageKey))
            {
                int value = PlayerPrefs.GetInt(StageKey);
                return value >= 0 && value <= (int)TutorialStage.FirstLineClearCelebrated
                    ? (TutorialStage)value : TutorialStage.Skipped;
            }
            // A positive record is evidence of a previously played round, unlike audio preferences.
            if (PlayerPrefs.GetInt(HighScoreKey, 0) > 0)
            {
                Save(TutorialStage.AllComplete);
                return TutorialStage.AllComplete;
            }
            return TutorialStage.NotStarted;
#endif
        }

        internal static bool ShouldStartGameplay(TutorialStage stage)
        {
            if (stage == TutorialStage.GameplayRules || stage == TutorialStage.PreparingTutorialBlocks ||
                stage == TutorialStage.AutoDragDemo)
            {
                return true;
            }

#if UNITY_EDITOR
            return stage == TutorialStage.MainMenuComplete;
#else
            // Version 1 wrote MainMenuComplete for established players as well.
            return stage == TutorialStage.MainMenuComplete && PlayerPrefs.GetInt(HighScoreKey, 0) == 0;
#endif
        }

        public static void Save(TutorialStage stage)
        {
#if UNITY_EDITOR
            editorStage = stage;
#else
            PlayerPrefs.SetInt(VersionKey, Version);
            PlayerPrefs.SetInt(StageKey, (int)stage);
            PlayerPrefs.Save();
#endif
        }
    }
}
