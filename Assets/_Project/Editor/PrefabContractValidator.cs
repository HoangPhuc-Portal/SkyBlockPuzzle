using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using BlockBlast.Grid;
using BlockBlast.Shape;

// Explicit, read-only validation. No OnValidate, automatic import hooks or runtime code.
public static class PrefabContractValidator
{
    public const string ReportFolder = "docs/refactor/prefab-system/";
    static readonly string[] ProtectedNames =
    {
        "SkyIslandSetting",
        "SkyIslandMainMenu",
        "SkyIslandLoading",
        "SkyIslandGameplay",
        "SkyIslandGameover",
        "SkyIsland"
    };

    public static bool IsProtected(string path) =>
        ProtectedNames.Any(n =>
        path == "Assets/_Project/_Assets/" + n ||
        path.StartsWith("Assets/_Project/_Assets/" + n + "/", StringComparison.Ordinal));

    static UnityEngine.Object Reference(Component owner, string field) => new SerializedObject(owner).FindProperty(field)?.objectReferenceValue;

    static void Required(Component owner, string field, string node, List<string> issues)
    {
        if (Reference(owner, field) == null)
        {
            issues.Add(node + ": required " + owner.GetType().Name + "." + field + " is missing");
        }
    }

    private static void RequiredFields(Component owner, string node, List<string> issues, string[] fields)
    {
        foreach (var field in fields)
        {
            Required(owner, field, node, issues);
        }
    }

    public static string[] Inspect(GameObject root)
    {
        var issues = new List<string>();
        foreach (var tr in root.GetComponentsInChildren<Transform>(true))
        {
            string node = AnimationUtility.CalculateTransformPath(tr, root.transform);
            var components = tr.GetComponents<Component>();
            if (components.Any(c => c == null))
            {
                issues.Add(node + ": Missing Script");
            }

            foreach (var group in components.Where(c => c != null).GroupBy(c => c.GetType()).Where(g => g.Count() > 1))
            {
                issues.Add(node + ": review duplicate " + group.Key.Name + " x" + group.Count());
            }

            foreach (var component in components.Where(c => c != null))
            {
                InspectSerializedProperties(component, node, issues);

                var cell = component as GridCell;
                if (cell != null)
                {
                    RequiredFields(cell, node, issues, new[]
                    {
                        "cellBackgroundRenderer",
                        "fillVisual",
                        "fillRenderer",
                        "highlightGlowVisual"
                    });

                    var fill = Reference(cell, "fillVisual") as GameObject;
                    var renderer = Reference(cell, "fillRenderer") as Renderer;
                    if (fill != null && renderer != null && renderer.gameObject != fill)
                    {
                        issues.Add(node + ": fillVisual/fillRenderer mismatch");
                    }
                }

                var piece = component as DraggableShape;
                if (piece != null)
                {
                    Required(piece, "blockTilePrefab", node, issues);
                    var tile = Reference(piece, "blockTilePrefab") as GameObject;
                    if (tile != null && tile.GetComponent<Image>() == null)
                    {
                        issues.Add(node + ": UI tile requires Image");
                    }

                    if (piece.GetComponent<RectTransform>() == null || piece.GetComponent<CanvasGroup>() == null)
                    {
                        issues.Add(node + ": draggable requires RectTransform and CanvasGroup");
                    }
                }

                var effect = component as BlockBlast.Effects.BubblePopEffect;
                if (effect != null && !effect.IsConfigured)
                {
                    issues.Add(node + ": incomplete bubble effect renderers");
                }

                var audio = component as BlockBlast.Managers.AudioManager;
                if (audio != null)
                {
                    RequiredFields(audio, node, issues, new[]
                    {
                        "sfxSource",
                        "bgmSource",
                        "blockPlaceClip",
                        "lineClearClip",
                        "gameOverClip",
                        "buttonClip",
                        "dragClip"
                    });
                }

                var rewards = component as BlockBlast.UI.RewardedGameplay;
                if (rewards != null)
                {
                    RequiredFields(rewards, node, issues, new[]
                    {
                        "provider",
                        "continueButton",
                        "gameOver",
                        "settings",
                        "reviveStatus"
                    });
                }

                var board = component as GridBoard;
                if (board != null)
                {
                    Required(board, "cellPrefab", node, issues);
                }

                var tray = component as TrayManager;
                if (tray != null)
                {
                    Required(tray, "shapePrefab", node, issues);
                    var data = new SerializedObject(tray);
                    var slots = data.FindProperty("slots");
                    if (slots == null || slots.arraySize != 3)
                    {
                        issues.Add(node + ": tray must have three slots");
                    }
                    else
                    {
                        for (int i = 0; i < slots.arraySize; i++)
                        {
                            if (slots.GetArrayElementAtIndex(i).objectReferenceValue == null)
                            {
                                issues.Add(node + ": missing tray slot " + i);
                            }
                        }
                    }

                    var shapes = data.FindProperty("availableShapes");
                    if (shapes == null || shapes.arraySize == 0)
                    {
                        issues.Add(node + ": empty Available Shapes");
                    }
                    else
                    {
                        for (int i = 0; i < shapes.arraySize; i++)
                        {
                            if (shapes.GetArrayElementAtIndex(i).objectReferenceValue == null)
                            {
                                issues.Add(node + ": missing ShapeData " + i);
                            }
                        }
                    }
                }

                var settings = component as BlockBlast.UI.SettingsPanel;
                if (settings != null)
                {
                    RequiredFields(settings, node, issues, new[]
                    {
                        "popup",
                        "music",
                        "sfx",
                        "haptic",
                        "open",
                        "close"
                    });
                }

                var loader = component as BlockBlast.UI.PlaySceneLoader;
                if (loader != null)
                {
                    RequiredFields(loader, node, issues, new[]
                    {
                        "playButton",
                        "loadingPanel",
                        "progressBar",
                        "percentage"
                    });
                }
            }
        }

        return issues.ToArray();
    }

    private static void InspectSerializedProperties(Component component, string node, List<string> issues)
    {
        var so = new SerializedObject(component);
        var it = so.GetIterator();
        while (it.Next(true))
        {
            if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == null &&
                it.objectReferenceInstanceIDValue != 0)
            {
                issues.Add(node + ": broken reference " + component.GetType().Name + "." + it.propertyPath);
            }

            if (it.propertyType == SerializedPropertyType.String && it.propertyPath.EndsWith(".m_MethodName", StringComparison.Ordinal) &&
                !string.IsNullOrEmpty(it.stringValue))
            {
                string call = it.propertyPath.Substring(0, it.propertyPath.Length - ".m_MethodName".Length);
                var target = so.FindProperty(call + ".m_Target")?.objectReferenceValue;
                if (target == null)
                {
                    issues.Add(node + ": UnityEvent target missing at " + call);
                }
                else if (!target.GetType()
                    .GetMethods(
                        System.Reflection.BindingFlags.Public |
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Instance)
                    .Any(m => m.Name == it.stringValue))
                {
                    issues.Add(node + ": UnityEvent method not found " + it.stringValue);
                }
            }
        }
    }

    [MenuItem("Block Blast/Prefabs/Validate open scene contracts")]
    public static void RunScene()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var issues = scene.GetRootGameObjects().SelectMany(r => Inspect(r).Select(i => r.name + "/" + i)).ToArray();
        Directory.CreateDirectory(ReportFolder);
        File.WriteAllText(ReportFolder + scene.name + "-contracts.json", Newtonsoft.Json.JsonConvert.SerializeObject(new
        {
            scene = scene.path,
            issues
        }, Newtonsoft.Json.Formatting.Indented));
        Debug.Log(scene.name + ": " + issues.Length + " prefab/component contract issues. See " + ReportFolder);
    }

    [MenuItem("Block Blast/Prefabs/Validate project prefab contracts")]
    public static void Run()
    {
        if (EditorApplication.isPlaying)
        {
            throw new InvalidOperationException("Run in Edit Mode.");
        }

        var reports = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p).Select(path =>
            new
            {
                path,
                protectedAsset = IsProtected(path),
                issues = Inspect(AssetDatabase.LoadAssetAtPath<GameObject>(path))
            }).ToArray();
        Directory.CreateDirectory(ReportFolder);
        File.WriteAllText(
            ReportFolder + "contract-validation.json",
            Newtonsoft.Json.JsonConvert.SerializeObject(reports, Newtonsoft.Json.Formatting.Indented));
        Debug.Log("Prefab contracts: " + reports.Length + " checked, " + reports.Sum(r => r.issues.Length) +
            " issues for review; report: " +
            ReportFolder +
            "contract-validation.json");
    }

    [MenuItem("Block Blast/Prefabs/Normalize audited references")]
    public static void NormalizeAuditedReferences()
    {
        if (EditorApplication.isPlaying)
        {
            throw new InvalidOperationException("Edit Mode required.");
        }

        var changes = new List<string>();
        foreach (string path in new[]
        {
            "Assets/_Project/Prefabs/UI/BlockTileUI.prefab",
            "Assets/_Project/Prefabs/UI/DraggableShape.prefab",
            "Assets/_Project/Prefabs/Shapes/GridCell.prefab"
        }

        )
        {
            if (IsProtected(path))
            {
                throw new InvalidOperationException("Protected prefab");
            }

            Directory.CreateDirectory("Temp/PrefabRefactor");
            string backup = "Temp/PrefabRefactor/" + Path.GetFileName(path);
            if (!File.Exists(backup))
            {
                File.Copy(path, backup);
            }

            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                bool changed = false;
                var image = root.GetComponent<Image>();
                if (image != null)
                {
                    var so = new SerializedObject(image);
                    var material = so.FindProperty("m_Material");
                    if (material.objectReferenceValue == null && material.objectReferenceInstanceIDValue != 0)
                    {
                        var effective = image.material;
                        material.objectReferenceValue = null;
                        so.ApplyModifiedPropertiesWithoutUndo();
                        if (image.material != effective)
                        {
                            throw new InvalidOperationException("Effective material changed");
                        }

                        changes.Add(path + ": cleared broken custom material; effective default material unchanged");
                        changed = true;
                    }
                }

                var view = root.GetComponent<BlockBlast.UI.CellView>();
                if (view != null)
                {
                    var so = new SerializedObject(view);
                    var field = so.FindProperty("background");
                    var renderer = root.GetComponent<SpriteRenderer>();
                    if (field.objectReferenceValue == null && renderer != null)
                    {
                        field.objectReferenceValue = renderer;
                        so.ApplyModifiedPropertiesWithoutUndo();
                        changes.Add(path + ": CellView.background explicitly assigned to existing root SpriteRenderer (same Configure fallback)");
                        changed = true;
                    }
                }

                if (changed)
                {
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        Directory.CreateDirectory(ReportFolder);
        File.WriteAllLines(ReportFolder + "changes.txt", changes);
        Run();
    }
}
