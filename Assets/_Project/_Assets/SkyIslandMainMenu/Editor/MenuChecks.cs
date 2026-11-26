using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor;
using BlockBlast.Menu;
using BlockBlast.UI;

public static class MenuChecks
{
    static IEnumerator routine; static double next, deadline;
    static int minimumFrame;
    static readonly StringBuilder log = new StringBuilder();
    static bool background; static float music, sfx; static int haptic; static bool hm, hs, hh;
    static bool soak;
    static EditorWindow gameView, simulator;
    static Rect simulatorPosition;
    static object sizeGroup;
    static int originalSizeIndex, originalCustomCount;
    static int record;
    static bool errorPause;
    static Type consoleType;
    static object errorPauseFlag;
    const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static void Check(bool pass, string message)
    {
        if (!pass)
            throw new Exception(message);
        log.AppendLine("PASS " + message);
    }
    public static string Validate()
    {
        var p = UnityEngine.Object.FindFirstObjectByType<MenuPresentation>();
        if (p == null)
            throw new Exception("Menu presentation missing");
        int missing = 0;
        foreach (var root in p.gameObject.scene.GetRootGameObjects())
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
        Check(missing == 0, "No missing scripts");
        foreach (var i in p.GetComponentsInChildren<Image>(true))
        if (i.material != null)
            Check(!ShaderUtil.ShaderHasError(i.material.shader), "Shader " + i.material.shader.name);
        Check(p.motes.Length == 18 && p.smoke.Length == 3 && p.leaves.Length == 3 && p.mist.Length == 4, "Fixed VFX pool 28 objects");
        Check(p.composition.GetComponentsInChildren<Transform>(true).All(t => !t.name.StartsWith("Cloud_")), "No floating-cloud objects");
        Check(p.explorerAnimator == null || p.explorerAnimator.runtimeAnimatorController != null, "Optional explorer controller valid");
        var settings = UnityEngine.Object.FindFirstObjectByType<MenuSettings>();
        Check(settings != null && settings.popup && settings.close && settings.music && settings.sfx && settings.haptic, "Settings references assigned");
        Check(p.playArt.GetComponent<Button>().onClick.GetPersistentEventCount() == 1, "Single persistent Play handler");
        Check(PrefabContractValidator.Inspect(settings.gameObject).Length == 0, "No broken serialized references");
        return "MainMenu reference validation PASS";
    }
    public static void SetView(int width, int height)
    {
        var assembly = typeof(Editor).Assembly;
        var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
        var singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
        var sizes = singleton.GetProperty("instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).GetValue(null);
        var groupType = assembly.GetType("UnityEditor.GameViewSizeGroupType");
        var group = sizesType.GetMethod("GetGroup").Invoke(sizes, new[] { Enum.Parse(groupType, "Android") });
        var sizeType = assembly.GetType("UnityEditor.GameViewSize");
        var kind = assembly.GetType("UnityEditor.GameViewSizeType");
        var size = Activator.CreateInstance(sizeType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[] { Enum.Parse(kind, "FixedResolution"), width, height, "Menu QA " + width + "x" + height }, null);
        group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { size });
        int count = (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null);
        var view = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
        view.GetType().GetProperty("selectedSizeIndex", Flags).SetValue(view, count - 1);
        view.Show();
        view.Focus();
    }
    [MenuItem("Block Blast/Main Menu/Run Play QA (5 minutes)")]
    public static void Run() => Start(true);

    [MenuItem("Block Blast/Main Menu/Run cleanup checks (Play Mode)")]
    public static void RunCleanup() => Start(false);

    static void Start(bool includeSoak)
    {
        if (!EditorApplication.isPlaying || routine != null || SceneManager.GetActiveScene().name != "MainMenu")
            throw new Exception("Enter Play Mode on MainMenu first");
        log.Clear();
        log.AppendLine("MainMenu QA " + DateTime.UtcNow.ToString("o"));
        soak = includeSoak;
        record = PlayerPrefs.GetInt("BlockBlast_HighScore", 0);
        background = Application.runInBackground;
        Application.runInBackground = true;
        consoleType = typeof(Editor).Assembly.GetType("UnityEditor.ConsoleWindow");
        errorPauseFlag = Enum.Parse(consoleType.GetNestedType("ConsoleFlags", BindingFlags.Public | BindingFlags.NonPublic), "ErrorPause");
        errorPause = (bool)consoleType.GetMethod("HasFlag", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, new[] { errorPauseFlag });
        consoleType.GetMethod("SetFlag", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, new[] { errorPauseFlag, (object)false });
        EditorApplication.isPaused = false;
        hm = PlayerPrefs.HasKey("UI.Music");
        hs = PlayerPrefs.HasKey("UI.SFX");
        hh = PlayerPrefs.HasKey("UI.Haptic");
        music = PlayerPrefs.GetFloat("UI.Music", .7f);
        sfx = PlayerPrefs.GetFloat("UI.SFX", 1);
        haptic = PlayerPrefs.GetInt("UI.Haptic", 1);
        var assembly = typeof(Editor).Assembly;
        var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
        var singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
        var sizes = singleton.GetProperty("instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).GetValue(null);
        sizeGroup = sizesType.GetMethod("GetGroup").Invoke(sizes, new[] { Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeGroupType"), "Android") });
        originalCustomCount = (int)sizeGroup.GetType().GetMethod("GetCustomCount").Invoke(sizeGroup, null);
        gameView = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
        originalSizeIndex = (int)gameView.GetType().GetProperty("selectedSizeIndex", Flags).GetValue(gameView);
        simulator = Resources.FindObjectsOfTypeAll<EditorWindow>().FirstOrDefault(w => w.GetType().FullName.Contains("SimulatorWindow"));
        if (simulator != null)
        {
            simulatorPosition = simulator.position;
            simulator.Close();
        }
        routine = Exercise();
        next = 0;
        minimumFrame = Time.frameCount;
        deadline = EditorApplication.timeSinceStartup + 480;
        EditorApplication.update += Tick;
    }
    static void Tick()
    {
        try
        {
            if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup > deadline)
                throw new Exception("Play stopped or timeout");
            if (EditorApplication.timeSinceStartup < next || Time.frameCount < minimumFrame)
                return;
            if (!routine.MoveNext())
            {
                Finish(null);
                return;
            }
            next = EditorApplication.timeSinceStartup + (routine.Current is float ? (float)routine.Current : 0);
            minimumFrame = Time.frameCount + 2;
        }
        catch (Exception e) { Finish(e.ToString()); }
    }
    static void Finish(string error)
    {
        EditorApplication.update -= Tick;
        routine = null;
        Application.runInBackground = background;
        gameView.GetType().GetProperty("selectedSizeIndex", Flags).SetValue(gameView, originalSizeIndex);
        int count = (int)sizeGroup.GetType().GetMethod("GetCustomCount").Invoke(sizeGroup, null);
        int builtin = (int)sizeGroup.GetType().GetMethod("GetBuiltinCount").Invoke(sizeGroup, null);
        for (int i = count - 1; i >= originalCustomCount; i--)
            sizeGroup.GetType().GetMethod("RemoveCustomSize").Invoke(sizeGroup, new object[] { builtin + i });
        if (!ReferenceEquals(simulator, null))
        {
            simulator = EditorWindow.GetWindow(simulator.GetType());
            simulator.position = simulatorPosition;
        }
        if (hm)
            PlayerPrefs.SetFloat("UI.Music", music);
        else
            PlayerPrefs.DeleteKey("UI.Music");
        if (hs)
            PlayerPrefs.SetFloat("UI.SFX", sfx);
        else
            PlayerPrefs.DeleteKey("UI.SFX");
        if (hh)
            PlayerPrefs.SetInt("UI.Haptic", haptic);
        else
            PlayerPrefs.DeleteKey("UI.Haptic");
        BlockBlast.Managers.AudioManager.Instance?.ReloadPreferences();
        PlayerPrefs.Save();
        consoleType.GetMethod("SetFlag", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, new[] { errorPauseFlag, (object)errorPause });
        if (PlayerPrefs.GetInt("BlockBlast_HighScore", 0) != record)
            error = "Saved BEST unexpectedly changed. " + error;
        log.AppendLine(error == null ? "ALL CHECKS PASSED" : error);
        Directory.CreateDirectory("Captures");
        File.WriteAllText("Captures/mainmenu-qa.txt", log.ToString());
        if (error != null)
            Debug.LogError(error);
        else
            Debug.Log("MainMenu QA PASS");
    }
    static IEnumerator Exercise()
    {
        Validate();
        foreach (int height in new[] { 960, 1080, 1170, 1200 })
        {
            SetView(540, height);
            yield return 1f;
            var p = UnityEngine.Object.FindFirstObjectByType<MenuPresentation>();
            Check(Screen.width == 540 && Screen.height == height, "Game View resolution " + height);
            foreach (var r in new[] { p.playArt, p.dragon, p.explorer, p.settings.GetComponent<RectTransform>() }.Where(r => r != null))
            {
                var corners = new Vector3[4];
                r.GetWorldCorners(corners);
                Check(corners.All(c => c.x >= -1 && c.x <= Screen.width + 1 && c.y >= -1 && c.y <= Screen.height + 1), "Visible " + r.name + " at " + height);
            }
            var viewSettings = UnityEngine.Object.FindFirstObjectByType<MenuSettings>();
            UIHit(viewSettings.play);
            UIHit(viewSettings.open);
            ScreenCapture.CaptureScreenshot("Captures/mainmenu-540x" + height + ".png");
            yield return .3f;
            viewSettings.Open();
            yield return .2f;
            UIHit(viewSettings.close);
            ScreenCapture.CaptureScreenshot("Captures/mainmenu-settings-540x" + height + ".png");
            yield return .3f;
            viewSettings.Close();
            yield return .2f;
            var viewLoader = UnityEngine.Object.FindFirstObjectByType<PlaySceneLoader>();
            var loading = (GameObject)typeof(PlaySceneLoader).GetField("loadingPanel", Flags).GetValue(viewLoader);
            var progress = (Slider)typeof(PlaySceneLoader).GetField("progressBar", Flags).GetValue(viewLoader);
            loading.SetActive(true);
            loading.transform.SetAsLastSibling();
            foreach (float value in new[] { 0f, .5f, 1f })
            {
                typeof(PlaySceneLoader).GetMethod("ShowProgress", Flags).Invoke(viewLoader, new object[] { value });
                Canvas.ForceUpdateCanvases();
                var fillCorners = new Vector3[4];
                progress.fillRect.GetWorldCorners(fillCorners);
                var track = (RectTransform)progress.transform;
                Check(fillCorners.All(c => track.rect.Contains((Vector2)track.InverseTransformPoint(c))), "Loading fill inside track at " + value + " / " + height);
            }
            typeof(PlaySceneLoader).GetMethod("ShowProgress", Flags).Invoke(viewLoader, new object[] { .5f });
            yield return .2f;
            ScreenCapture.CaptureScreenshot("Captures/mainmenu-loading-540x" + height + ".png");
            yield return .3f;
            loading.SetActive(false);
        }
        var settings = UnityEngine.Object.FindFirstObjectByType<MenuSettings>();
        var original = (Vector3)typeof(ButtonFeedback).GetField("originalScale", Flags).GetValue(settings.open.GetComponent<ButtonFeedback>());
        for (int i = 0; i < 4; i++)
        {
            settings.open.onClick.Invoke();
            yield return .2f;
            Check(settings.IsOpen && !settings.play.interactable, "Settings opens and blocks Play");
            settings.close.onClick.Invoke();
            double until = EditorApplication.timeSinceStartup + 2;
            while (Vector3.Distance(settings.open.transform.localScale, original) > .00001f && EditorApplication.timeSinceStartup < until)
                yield return .05f;
            Check(!settings.IsOpen && settings.play.interactable && Vector3.Distance(settings.open.transform.localScale, original) < .00001f, "Settings closes and restores scale");
        }
        for (int i = 0; i < 4; i++)
        {
            settings.Open();
            yield return .15f;
            settings.popup.SetActive(false);
            double until = EditorApplication.timeSinceStartup + 2;
            do
            {
                yield return .05f;
            } while ((!settings.play.interactable || Vector3.Distance(settings.open.transform.localScale, original) > .00001f) && EditorApplication.timeSinceStartup < until);
            Check(!settings.IsOpen && settings.play.interactable && Vector3.Distance(settings.open.transform.localScale, original) < .001f, "External popup hide restores Play and scale");
            settings.Open();
            settings.enabled = false;
            yield return .15f;
            Check(!settings.IsOpen && settings.play.interactable && settings.open.transform.localScale == original, "Disable closes Settings and restores Play");
            settings.enabled = true;
            int listeners = (int)typeof(UIRefactorChecks).GetMethod("Listeners", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { settings.open.onClick, settings, "Open" });
            Check(listeners == 1, "Exactly one Open listener after enable cycle");
        }
        settings.play.interactable = false;
        settings.popup.SetActive(true);
        yield return .15f;
        settings.Close();
        Check(!settings.play.interactable, "Closing Settings preserves an existing Play lock");
        settings.play.interactable = true;
        var events = UnityEngine.EventSystems.EventSystem.current;
        events.SetSelectedGameObject(settings.open.gameObject);
        UnityEngine.EventSystems.ExecuteEvents.Execute(settings.open.gameObject, new UnityEngine.EventSystems.BaseEventData(events), UnityEngine.EventSystems.ExecuteEvents.submitHandler);
        Check(settings.IsOpen, "Navigation Submit opens Settings");
        events.SetSelectedGameObject(settings.close.gameObject);
        UnityEngine.EventSystems.ExecuteEvents.Execute(settings.close.gameObject, new UnityEngine.EventSystems.BaseEventData(events), UnityEngine.EventSystems.ExecuteEvents.submitHandler);
        Check(!settings.IsOpen && settings.play.interactable, "Navigation Submit closes Settings");
        settings.Open();
        settings.music.value = .31f;
        settings.sfx.value = .42f;
        settings.haptic.isOn = false;
        Check(Mathf.Abs(PlayerPrefs.GetFloat("UI.Music") - .31f) < .001f && Mathf.Abs(BlockBlast.Managers.AudioManager.Instance.MusicVolume - .31f) < .001f, "Music saved/applied immediately");
        Check(Mathf.Abs(PlayerPrefs.GetFloat("UI.SFX") - .42f) < .001f && PlayerPrefs.GetInt("UI.Haptic") == 0, "SFX and haptic saved");
        ScreenCapture.CaptureScreenshot("Captures/mainmenu-settings.png");
        yield return .3f;
        settings.Close();
        var cancelledLoader = UnityEngine.Object.FindFirstObjectByType<PlaySceneLoader>();
        cancelledLoader.Play();
        yield return .25f;
        cancelledLoader.enabled = false;
        yield return .2f;
        Check(settings.play.interactable && settings.open.interactable && !UnityEngine.Object.FindFirstObjectByType<MenuPresentation>().IsReacting, "Cancelled loading reaction restores menu input");
        cancelledLoader.enabled = true;
        for (int cycle = 0; cycle < 3; cycle++)
        {
            var p = UnityEngine.Object.FindFirstObjectByType<MenuPresentation>();
            var loader = p.playArt.GetComponent<PlaySceneLoader>();
            loader.Play();
            loader.Play();
            loader.Play();
            yield return .45f;
            Check(SceneManager.GetActiveScene().name == "MainMenu" && p.IsReacting, "Play reaction precedes scene load");
            yield return .5f;
            ScreenCapture.CaptureScreenshot("Captures/mainmenu-departure.png");
            double limit = EditorApplication.timeSinceStartup + 30;
            while (SceneManager.GetActiveScene().name != "GamePlay" && EditorApplication.timeSinceStartup < limit)
                yield return .2f;
            Check(SceneManager.GetActiveScene().name == "GamePlay", "Play loads Gameplay exactly once cycle " + cycle);
            Check(BlockBlast.Shape.TrayManager.Instance.Pieces.Count(x => x != null) == 3, "Gameplay initializes 3 pieces");
            Check(BlockBlast.Grid.GridBoard.Instance.GetComponentsInChildren<BlockBlast.Grid.GridCell>(true).Length == 64, "Gameplay keeps 64 cells");
            Check(BlockBlast.Managers.GameManager.Instance.CurrentScore == 0 && PlayerPrefs.GetInt("BlockBlast_HighScore", 0) == record, "New game score zero; saved BEST unchanged");
            SceneManager.LoadScene("MainMenu");
            yield return 1f;
            Check(UnityEngine.Object.FindObjectsByType<MenuPresentation>(FindObjectsSortMode.None).Length == 1, "Return has exactly one menu controller");
        }
        if (!soak)
            yield break;
        var menu = UnityEngine.Object.FindFirstObjectByType<MenuPresentation>();
        int count = menu.GetComponentsInChildren<Transform>(true).Length;
        long memory = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
        float start = menu.AnimationTime;
        for (int i = 0; i < 10; i++)
        {
            yield return 30f;
            Check(menu.GetComponentsInChildren<Transform>(true).Length == count, "Pool stable at " + ((i + 1) * 30) + " seconds");
            log.AppendLine("sample: allocated=" + UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() + " batches=" + UnityStats.batches + " drawCalls=" + UnityStats.drawCalls);
            File.WriteAllText("Captures/mainmenu-qa-progress.txt", log.ToString());
        }
        Check(menu.AnimationTime > start + 100, "Ambient animation advances during soak");
        log.AppendLine("5 minute soak memory delta=" + (UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() - memory) + " bytes (whole Editor/player, not device performance)");
        ScreenCapture.CaptureScreenshot("Captures/mainmenu-final.png");
        yield return .3f;
    }

    static void UIHit(Button button)
    {
        var rect = (RectTransform)button.transform;
        var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
        var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        var point = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center));
        var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        var events = UnityEngine.EventSystems.EventSystem.current;
        events.RaycastAll(new UnityEngine.EventSystems.PointerEventData(events) { position = point }, hits);
        Check(hits.Count > 0 && hits[0].gameObject.GetComponentInParent<Button>() == button, "Top raycast reaches " + button.name);
    }
}
