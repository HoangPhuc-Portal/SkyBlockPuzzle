using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Explicit Editor commands only. Never runs automatically or changes runtime layout.
public static class SceneHierarchyOrganizer
{
    const string Folder = "docs/refactor/scene-hierarchy/";
    static readonly string[] Paths =
    {
        "Assets/Scenes/MainMenu.unity",
        "Assets/Scenes/GamePlay.unity"
    };

    static string Id(UnityEngine.Object o) => GlobalObjectId.GetGlobalObjectIdSlow(o).ToString();

    static IEnumerable<Transform> All(Scene scene) => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true));

    static string HierarchyPath(Transform t) => t.parent == null ? t.name : HierarchyPath(t.parent) + "/" + t.name;

    static string Serialized(Component c)
    {
        var data = JObject.Parse(EditorJsonUtility.ToJson(c));
        if (c is Transform)
        {
            foreach (string key in new[]
            {
                "m_Father",
                "m_RootOrder"
            }

            )
            {
                data.Remove(key);
            }
        }

        return data.ToString(Newtonsoft.Json.Formatting.None);
    }

    static JObject Snapshot(Scene scene)
    {
        var result = new JObject();
        foreach (var t in All(scene))
        {
            var components = new JObject();
            foreach (var c in t.GetComponents<Component>())
            {
                if (c != null)
                {
                    components[Id(c)] = Serialized(c);
                }
            }

            var corners = new Vector3[4];
            if (t is RectTransform)
            {
                ((RectTransform)t).GetWorldCorners(corners);
            }

            result[Id(t.gameObject)] = JObject.FromObject(new
            {
                name = t.name,
                path = HierarchyPath(t),
                active = t.gameObject.activeSelf,
                worldPosition = new[] { t.position.x, t.position.y, t.position.z },
                worldRotation = new[] { t.rotation.x, t.rotation.y, t.rotation.z, t.rotation.w },
                worldScale = new[] { t.lossyScale.x, t.lossyScale.y, t.lossyScale.z },
                corners = corners.Select(v => new[] { v.x, v.y, v.z }).ToArray(),
                components = components,
                prefab = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject),
                prefabStatus = PrefabUtility.GetPrefabInstanceStatus(t.gameObject).ToString()
            }, new Newtonsoft.Json.JsonSerializer { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
        }

        return result;
    }

    static void Group(Scene scene, string label, string[] names)
    {
        var roots = scene.GetRootGameObjects();
        if (roots.Any(r => r.name == label))
        {
            throw new Exception("Group already exists: " + label);
        }

        var children = roots.Where(r => names.Contains(r.name)).ToArray();
        if (children.Length != names.Length)
        {
            throw new Exception("Expected roots not found for " + label);
        }

        if (children.Any(r => r.GetComponent<RectTransform>() != null || r.GetComponentsInChildren<Animator>(true).Length > 0))
        {
            throw new Exception("Unsafe animated/UI root in " + label);
        }

        var group = new GameObject(label);
        SceneManager.MoveGameObjectToScene(group, scene);
        Undo.RegisterCreatedObjectUndo(group, "Organize scene roots");
        group.transform.SetSiblingIndex(children.Min(r => r.transform.GetSiblingIndex()));
        foreach (var child in children)
        {
            // Identity parent keeps both local and world transforms unchanged.
            var position = child.transform.localPosition;
            var rotation = child.transform.localRotation;
            var scale = child.transform.localScale;
            Undo.SetTransformParent(child.transform, group.transform, "Group scene roots");
            child.transform.localPosition = position;
            child.transform.localRotation = rotation;
            child.transform.localScale = scale;
        }
    }

    [MenuItem("Block Blast/Hierarchy/Organize audited scene roots")]
    public static void Run()
    {
        if (EditorApplication.isPlaying)
        {
            throw new Exception("Edit Mode required");
        }

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i).isDirty)
            {
                throw new Exception("Save/review existing scene changes first");
            }
        }

        Directory.CreateDirectory(Folder);
        var setup = EditorSceneManager.GetSceneManagerSetup();
        var reports = new List<object>();
        try
        {
            foreach (var path in Paths)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var before = Snapshot(scene);
                File.WriteAllText(Folder + scene.name + "-state-before.json", before.ToString());
                bool menu = scene.name == "MainMenu";
                Group(
                    scene,
                    "SceneLighting",
                    menu ? new[] { "Main Camera", "Directional Light" } : new[] { "Main Camera", "Directional Light", "Global Volume" });
                Group(
                    scene,
                    "Environment",
                    menu ?
                    new[] { "Background", "MainMenuEnvironment" } :
                    new[] {
                    "Background",
                    "BackgroundDimWorld",
                    "BackgroundSoftLayer",
                    "GamePlayEnvironment",
                    "ComboEnvironment",
                    "GameplayExtendedSky" });
                if (!menu)
                {
                    var state = scene.GetRootGameObjects().Single(r => r.name == "_Managers");
                    Undo.RecordObject(state, "Clarify GameStateManager root");
                    state.name = "GameStateManager";
                }

                var after = Snapshot(scene);
                var errors = new List<string>();
                foreach (var pair in before)
                {
                    var actual = after[pair.Key];
                    if (actual == null)
                    {
                        errors.Add("Missing object " + pair.Key);
                        continue;
                    }

                    foreach (var property in ((JObject)pair.Value).Properties())
                    {
                        if (property.Name == "path")
                        {
                            continue;
                        }

                        if (property.Name == "name" && (string)property.Value == "_Managers" && (string)actual["name"] == "GameStateManager")
                        {
                            continue;
                        }

                        if (!JToken.DeepEquals(property.Value, actual[property.Name]))
                        {
                            errors.Add((string)pair.Value["path"] + ": changed " + property.Name);
                        }
                    }
                }

                if (errors.Count > 0)
                {
                    throw new Exception(string.Join("\n", errors));
                }

                if (!EditorSceneManager.SaveScene(scene))
                {
                    throw new Exception("Could not save " + path);
                }

                File.WriteAllText(Folder + scene.name + "-state-after.json", after.ToString());
                File.WriteAllLines(Folder + scene.name + "-after.txt", All(scene).Select(t => HierarchyPath(t)));
                reports.Add(new
                {
                    scene = path,
                    existingObjects = before.Count,
                    addedGroups = 2,
                    verified = true
                });
                File.WriteAllText(
                    Folder + "verification.json",
                    Newtonsoft.Json.JsonConvert.SerializeObject(reports, Newtonsoft.Json.Formatting.Indented));
            }
        }
        finally
        {
            EditorSceneManager.RestoreSceneManagerSetup(setup);
        }

        Debug.Log("Hierarchy organization verified: transforms, UI corners, component data/references and prefab links preserved.");
    }
}
