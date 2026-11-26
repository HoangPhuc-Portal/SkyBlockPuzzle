using BlockBlast.Difficulty;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DifficultyConfig))]
public sealed class DifficultyConfigEditor : Editor
{
    private static bool showProgression = true;
    private static bool showSingle = true;
    private static bool showPressure = true;
    private static bool showRescue = true;
    private static bool showTrayRules = true;
    private static bool showBudget = false;
    private static bool showDebug = true;
    private static bool showLegacy = false;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(serializedObject.FindProperty("enabledDda"),
            new GUIContent("Enable DDA", "Bật/tắt toàn bộ hệ thống điều chỉnh độ khó tự động."));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("shapeWeights"),
            new GUIContent("Shape Weights", "Trọng số riêng cho từng hình dạng block."), true);

        SerializedProperty v2 = serializedObject.FindProperty("v2");
        if (v2 != null)
        {
            showProgression = EditorGUILayout.Foldout(showProgression, "1. Difficulty Thresholds & Adjustment Speed", true);
            if (showProgression)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("scoreProgress"),
                    new GUIContent("Score Progress Curve"));
                Fields(v2,
                    "MinReferenceScore", "AbsoluteScoreReference", "AbsoluteScoreBlend",
                    "ExperienceTurns", "ProgressionTurnsReference", "TurnProgressionWeight",
                    "FirstRunCount", "FirstRunCurveTurns", "FirstRunProgress", "FirstRunCap",
                    "UseBlendedReference", "BlendAfterRuns", "HistoryRuns", "BestReferenceWeight",
                    "RecentReferencePercentile", "ScoreWeight", "MaxUp", "MaxDown",
                    "PerformanceWindow", "EmaTurns", "StartPerformance", "ClearWeight",
                    "MultiClearWeight", "ComboWeight", "MobilityWeight", "DeadCellWeight",
                    "ComboReference", "UseTimingSignal", "TimingWeight", "FastSeconds", "MaxTimingSeconds");
                EditorGUI.indentLevel--;
            }

            showSingle = EditorGUILayout.Foldout(showSingle, "2. Single Cell (1x1) Control", true);
            if (showSingle)
            {
                EditorGUI.indentLevel++;
                Fields(v2,
                    "SingleNormalRate", "SingleHardRate", "SingleCooldownTrays",
                    "SingleHistoryWindow", "SingleMaxInWindowNormal", "SingleMaxInWindowHard",
                    "MaxSinglePerTray");
                EditorGUI.indentLevel--;
            }

            showPressure = EditorGUILayout.Foldout(showPressure, "3. Board Pressure Thresholds", true);
            if (showPressure)
            {
                EditorGUI.indentLevel++;
                Fields(v2,
                    "OccupancyLow", "OccupancyHigh", "ViabilityLow", "ViabilityHigh",
                    "DeadLow", "DeadHigh", "FragmentationLow", "FragmentationHigh",
                    "RectangleLow", "RectangleHigh", "OccupancyPressure", "ViabilityPressure",
                    "DeadPressure", "FragmentationPressure", "RectanglePressure",
                    "PressureLow", "PressureHigh", "NearLineCells");
                EditorGUI.indentLevel--;
            }

            showRescue = EditorGUILayout.Foldout(showRescue, "4. Rescue Thresholds & Cooldown", true);
            if (showRescue)
            {
                EditorGUI.indentLevel++;
                Fields(v2,
                    "RescuePressureThreshold", "RescueRecoverThreshold", "RescueNoClearTurns",
                    "RescueStrength", "ReliefStrength", "ReliefBoost", "ReliefDecay",
                    "HighPressureHands", "RescueDurationTrays", "RescueCooldownTrays",
                    "RescueWindowTrays", "MaxRescuesPerWindow", "RescueHardMultiplier",
                    "RescueSmallBlockBoost");
                EditorGUI.indentLevel--;
            }

            showTrayRules = EditorGUILayout.Foldout(showTrayRules, "5. Tier Weights & Tray Diversity / History", true);
            if (showTrayRules)
            {
                EditorGUI.indentLevel++;
                Fields(v2,
                    "MinEasyWeight", "TierCurve", "NoHardBelow", "OneHardBelow", "ThreeHardAbove",
                    "NoAllEasyAbove", "MaxSameSourcePerTray", "MaxSameVariant", "MaxHardStreak",
                    "MaxConsecutiveClearTrays", "RecencyHands", "RecencyPenalty");
                EditorGUI.indentLevel--;
            }

            showBudget = EditorGUILayout.Foldout(showBudget, "6. Simulation Budget & Scoring", true);
            if (showBudget)
            {
                EditorGUI.indentLevel++;
                Fields(v2,
                    "RequireAllBelow", "PreferAllThrough", "PreferAllChance",
                    "CandidateCount", "RetryCandidates", "CandidateNodes", "TrayNodes",
                    "SolutionCap", "MinSolutions", "MaxMilliseconds", "Temperature",
                    "RetryHardMultiplier", "ClearPreference", "RarityPreference",
                    "DiversityBonus", "FragmentationPenalty", "ImmediateClearPenalty",
                    "IncompletePenalty", "MinSolutionsPenalty", "SafeClearBias");
                EditorGUI.indentLevel--;
            }
        }

        showDebug = EditorGUILayout.Foldout(showDebug, "7. Debug & Testing (Editor / Dev Build Only)", true);
        if (showDebug)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("showDebugOverlay"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("logDecisions"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("debugSeed"));
            EditorGUI.indentLevel--;
        }

        showLegacy = EditorGUILayout.Foldout(showLegacy, "Legacy Recovery Settings", true);
        if (showLegacy)
        {
            EditorGUI.indentLevel++;
            Fields(serializedObject,
                "scoreRatios", "firstRunScore", "firstRunPlacements", "firstRunLines",
                "firstRunWeights", "indexWeights", "historyLength", "useSpeed",
                "fastSeconds", "speedInfluence", "performanceForChallenge", "opportunityForChallenge",
                "comboReference", "occupancyRange", "dangerThresholds", "dangerWeights",
                "legalPlacementReference", "increaseStep", "decreaseStep", "pressureAdjustment",
                "hardRelief", "easyFloor", "noClearReliefTurns", "reliefHands",
                "struggleClearRate", "tinyHandLimit", "maxHardPerHand", "contextFloor",
                "candidateAttempts", "searchNodeBudget", "searchMilliseconds", "bands");
            EditorGUI.indentLevel--;
        }

        serializedObject.ApplyModifiedProperties();
    }

    private static void Fields(SerializedProperty parent, params string[] names)
    {
        foreach (string name in names)
        {
            SerializedProperty prop = parent.FindPropertyRelative(name);
            if (prop != null) EditorGUILayout.PropertyField(prop, true);
        }
    }

    private static void Fields(SerializedObject obj, params string[] names)
    {
        foreach (string name in names)
        {
            SerializedProperty prop = obj.FindProperty(name);
            if (prop != null) EditorGUILayout.PropertyField(prop, true);
        }
    }
}
