using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using BlockBlast.UI;
using BlockBlast.Menu;
using BlockBlast.Managers;

// Explicit QA only. No asset/scene writes and no changes to saved audio or score preferences.
public static class UIRefactorChecks
{
    const string Folder = "docs/refactor/ui-system/";
    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static IEnumerator routine;
    static double next, deadline;
    static int minimumFrame;
    static bool background;
    static string resultFile;
    static readonly List<string> log = new List<string>();

    static T Get<T>(object o, string name) => (T)o.GetType().GetField(name, Fields).GetValue(o);

    static void Require(bool ok, string message)
    {
        if (!ok)
        {
            throw new Exception(message);
        }
    }

    static void Pass(string message) => log.Add("PASS: " + message);

    static int Listeners(UnityEventBase e, object owner, string method)
    {
        var calls = typeof(UnityEventBase).GetField("m_Calls", Fields).GetValue(e);
        var runtime = (IEnumerable)calls.GetType().GetField("m_RuntimeCalls", Fields).GetValue(calls);
        int count = 0;
        var target = owner.GetType().GetMethod(method, Fields);
        foreach (var call in runtime)
        {
            if ((bool)call.GetType().GetMethod("Find").Invoke(call, new object[] { owner, target }))
            {
                count++;
            }
        }

        return count;
    }

    static void Start(IEnumerator exercise, string file, double seconds)
    {
        if (!EditorApplication.isPlaying || routine != null)
        {
            throw new Exception("Enter Play Mode; run one UI check at a time.");
        }

        background = Application.runInBackground;
        Application.runInBackground = true;
        log.Clear();
        Directory.CreateDirectory(Folder);
        routine = exercise;
        resultFile = file;
        next = 0;
        minimumFrame = 0;
        deadline = EditorApplication.timeSinceStartup + seconds;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup < deadline &&
            (EditorApplication.timeSinceStartup < next || Time.frameCount < minimumFrame))
        {
            return;
        }

        try
        {
            Require(EditorApplication.isPlaying && EditorApplication.timeSinceStartup < deadline, "Play stopped or check timed out");
            if (!routine.MoveNext())
            {
                Finish(null);
                return;
            }

            next = EditorApplication.timeSinceStartup + (routine.Current is float delay ? delay : 0);
            minimumFrame = Time.frameCount + 2;
        }
        catch (Exception e)
        {
            Finish(e.ToString());
        }
    }

    static void Finish(string error)
    {
        EditorApplication.update -= Tick;
        (routine as IDisposable)?.Dispose();
        routine = null;
        Application.runInBackground = background;
        if (error != null)
        {
            log.Add("FAIL: " + error);
        }
        else
        {
            log.Add("ALL PASS (Editor UI checks; no native ad validation).");
        }

        File.WriteAllLines(Folder + resultFile, log);
        if (error == null)
        {
            Debug.Log(string.Join("\n", log));
        }
        else
        {
            Debug.LogError(error);
        }
    }

    [MenuItem("Block Blast/UI/Run lifecycle checks (Play Mode)")]
    static void RunLifecycle() => Start(Lifecycle(), "lifecycle-after.txt", 100);

    [MenuItem("Block Blast/UI/Run responsive checks (Play Mode)")]
    static void RunResponsive() => Start(Responsive(), "responsive-after.txt", 150);

    static IEnumerator Lifecycle()
    {
        using (var view = new ViewScope())
        {
            view.Set(540, 1170);
            yield return .7f;
            var probe = new GameObject("Isolated UI feedback check", typeof(RectTransform), typeof(Button));
            try
            {
                probe.transform.localScale = new Vector3(1.25f, .8f, 1);
                var rest = probe.transform.localScale;
                probe.SetActive(false);
                var feedback = probe.AddComponent<ButtonFeedback>();
                probe.SetActive(true);
                var button = probe.GetComponent<Button>();
                var pointer = new PointerEventData(EventSystem.current)
                {
                    button = PointerEventData.InputButton.Left
                };
                button.interactable = false;
                feedback.OnPointerDown(pointer);
                yield return .15f;
                Require(probe.transform.localScale == rest, "Disabled button changed scale");
                button.interactable = true;
                pointer.button = PointerEventData.InputButton.Right;
                feedback.OnPointerDown(pointer);
                yield return .15f;
                Require(probe.transform.localScale == rest, "Right click changed scale");
                pointer.button = PointerEventData.InputButton.Left;
                for (int i = 0; i < 4; i++)
                {
                    feedback.OnPointerDown(pointer);
                    yield return .02f;
                    feedback.OnPointerExit(pointer);
                }

                yield return .15f;
                Require(Vector3.Distance(probe.transform.localScale, rest) < .00001f, "Pointer exit scale drift");
                Pass("Button feedback ignores disabled/right click; repeated press/exit restores authored nonuniform scale");
            }
            finally
            {
                if (probe != null)
                {
                    UnityEngine.Object.DestroyImmediate(probe);
                }
            }

            SceneManager.LoadScene("MainMenu");
            yield return 1f;
            var menu = UnityEngine.Object.FindFirstObjectByType<MenuSettings>();
            var menuScale = menu.open.transform.localScale;
            for (int i = 0; i < 5; i++)
            {
                menu.enabled = false;
                menu.enabled = true;
                Require(Listeners(menu.open.onClick, menu, "Open") == 1, "Duplicate menu Open listener");
                menu.open.onClick.Invoke();
                menu.open.onClick.Invoke();
                yield return .15f;
                Require(menu.IsOpen && !menu.play.interactable, "Menu popup not modal");
                PopupRaycast(menu.close, menu.popup);
                menu.close.onClick.Invoke();
                yield return .15f;
                Require(
                    !menu.IsOpen && menu.play.interactable && Vector3.Distance(menu.open.transform.localScale, menuScale) < .00001f,
                    "Menu close scale/input drift");
            }

            Pass("MainMenu five enable/open/double-click/close cycles; exactly one listener, popup raycast and scale restored");
            Capture(Folder + "MainMenu-after.png");
            yield return .2f;
            SceneManager.LoadScene("GamePlay");
            yield return 1f;
            view.Set(540, 1170);
            yield return 1f;
            var settings = UnityEngine.Object.FindFirstObjectByType<SettingsPanel>();
            var gm = GameManager.Instance;
            var open = Get<Button>(settings, "open");
            var popup = Get<GameObject>(settings, "popup");
            var scale = open.transform.localScale;
            for (int i = 0; i < 5; i++)
            {
                settings.enabled = false;
                settings.enabled = true;
                Require(Listeners(open.onClick, settings, "Open") == 1, "Duplicate gameplay Open listener");
                open.onClick.Invoke();
                yield return .15f;
                Require(settings.IsOpen && gm.RewardModalOpen, "Settings not modal");
                PopupRaycast(Get<Button>(settings, "close"), popup);
                settings.enabled = false;
                Require(
                    !settings.IsOpen && !gm.RewardModalOpen && open.transform.localScale == scale,
                    "Settings disable left modal/input/scale");
                settings.enabled = true;
            }

            popup.SetActive(true);
            yield return .15f;
            Require(gm.RewardModalOpen, "External popup open did not lock input");
            popup.SetActive(false);
            yield return .15f;
            Require(!gm.RewardModalOpen, "External popup hide did not release input");
            Pass("Gameplay five settings cycles; disable/external-hide releases modal and original scale; no duplicate listener");
            Capture(Folder + "GamePlay-after.png");
            yield return .2f;
            var flow = UnityEngine.Object.FindFirstObjectByType<GameOverController>();
            gm.ConfirmGameOver();
            flow.enabled = false;
            Require(!flow.IsPopupVisible && !Get<CanvasGroup>(flow, "group").blocksRaycasts, "Disabled GameOver blocks UI");
            flow.enabled = true;
            yield return 1f;
            Require(flow.IsPopupVisible && flow.CanRequestRevive && gm.IsInputLocked, "GameOver did not recover after interrupted opening");
            Require(Listeners(Get<Button>(flow, "replayButton").onClick, flow, "Replay") == 1, "Duplicate Replay listener");
            PopupRaycast(Get<Button>(flow, "replayButton"), Get<GameObject>(flow, "popup"));
            Capture(Folder + "GameOver-after.png");
            yield return .2f;
            Pass("GameOver interrupted opening recovers; hidden CanvasGroup cannot raycast; replay listener exactly one");
            SceneManager.LoadScene("MainMenu");
            yield return 1f;
            var loader = UnityEngine.Object.FindFirstObjectByType<PlaySceneLoader>();
            loader.Play();
            loader.gameObject.SetActive(false);
            loader.gameObject.SetActive(true);
            Require(!Get<bool>(loader, "loading") && Get<Button>(loader, "playButton").interactable, "Cancelled Play stayed locked");
            Require(!UnityEngine.Object.FindFirstObjectByType<MenuPresentation>().IsReacting, "Cancelled Play reaction stuck");
            Pass("Disable before native load restores Play/reaction/loading state");
            loader.Play();
            loader.Play();
            double until = EditorApplication.timeSinceStartup + 25;
            bool loadingSeen = false;
            while (SceneManager.GetActiveScene().name != "GamePlay" && EditorApplication.timeSinceStartup < until)
            {
                if (loader != null && Get<GameObject>(loader, "loadingPanel").activeInHierarchy)
                {
                    loadingSeen = true;
                    float value = Get<Slider>(loader, "progressBar").value;
                    Require(value >= 0 && value <= 1, "Loading progress out of range");
                    if (Get<AsyncOperation>(loader, "operation") != null)
                    {
                        loader.enabled = false; // Pending native operation must still activate.
                    }
                }

                yield return 0f;
            }

            Require(SceneManager.GetActiveScene().name == "GamePlay" && loadingSeen, "Loading interrupted at activation did not finish");
            Require(BlockBlast.Shape.TrayManager.Instance.Pieces.Count(p => p != null) == 3, "Tray not initialized");
            Pass("Double Play starts one transition; loading rendered; disabling pending load still activates Gameplay with three pieces");
            SceneManager.LoadScene("MainMenu");
            yield return 1f;
        }
    }

    static void Capture(string path)
    {
        var type = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
        var window = EditorWindow.GetWindow(type);
        var size = (Vector2)type.GetProperty("targetRenderSize", Fields).GetValue(window);
        var target = (RenderTexture)type.GetMethod("RenderView", Fields).Invoke(window, new object[] { size, false });
        var previous = RenderTexture.active;
        var texture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        try
        {
            RenderTexture.active = target;
            texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            if (SystemInfo.graphicsUVStartsAtTop)
            {
                var pixels = texture.GetPixels32();
                var row = new Color32[target.width];
                for (int y = 0; y < target.height / 2; y++)
                {
                    int a = y * target.width, b = (target.height - 1 - y) * target.width;
                    Array.Copy(pixels, a, row, 0, target.width);
                    Array.Copy(pixels, b, pixels, a, target.width);
                    Array.Copy(row, 0, pixels, b, target.width);
                }

                texture.SetPixels32(pixels);
            }

            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            UnityEngine.Object.DestroyImmediate(texture);
        }
    }

    static void PopupRaycast(Button button, GameObject popup)
    {
        Canvas.ForceUpdateCanvases();
        var rect = (RectTransform)button.transform;
        var canvas = button.GetComponentInParent<Canvas>();
        var camera = canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
        var point = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center));
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = point }, hits);
        Require(
            hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(popup.transform),
            "Popup raycast: " + popup.name + ", screen=" + Screen.width + "x" + Screen.height + ", point=" + point + ", camera=" +
            (camera == null ? "overlay" : camera.pixelRect.ToString()) +
            ", hits=" +
            string.Join(",", hits.Select(h => h.gameObject.name)));
    }

    static void InScreen(RectTransform rect, string label, float transparentPadding = 1)
    {
        var canvas = rect.GetComponentInParent<Canvas>().rootCanvas;
        var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        foreach (var corner in corners)
        {
            var p = RectTransformUtility.WorldToScreenPoint(camera, corner);
            Require(
                p.x >= -transparentPadding && p.x <= Screen.width + transparentPadding && p.y >= -transparentPadding &&
                p.y <= Screen.height + transparentPadding,
                label + " outside screen: " + p + " at " + Screen.width + "x" + Screen.height);
        }
    }

    static IEnumerator Responsive()
    {
        using (var view = new ViewScope())
        {
            foreach (int height in new[]
            {
                960,
                1080,
                1170,
                1200
            }

            )
            {
                view.Set(540, height);
                SceneManager.LoadScene("MainMenu");
                yield return .8f;
                Canvas.ForceUpdateCanvases();
                Require(Screen.width == 540 && Screen.height == height, "Game View resolution not applied");
                var menu = UnityEngine.Object.FindFirstObjectByType<MenuSettings>();
                InScreen((RectTransform)menu.play.transform, "Play");
                InScreen((RectTransform)menu.open.transform, "Menu Settings");
                Capture(Folder + "MainMenu-540x" + height + ".png");
                yield return .15f;
                menu.Open();
                yield return .15f;
                InScreen((RectTransform)menu.popup.transform.Find("Panel"), "Menu Settings panel");
                PopupRaycast(menu.close, menu.popup);
                Capture(Folder + "MenuSettings-540x" + height + ".png");
                yield return .15f;
                menu.Close();
                var loader = UnityEngine.Object.FindFirstObjectByType<PlaySceneLoader>();
                var loading = Get<GameObject>(loader, "loadingPanel");
                loading.SetActive(true);
                loading.transform.SetAsLastSibling();
                typeof(PlaySceneLoader).GetMethod("ShowProgress", Fields).Invoke(loader, new object[] { .5f });
                yield return .15f;
                InScreen((RectTransform)Get<Slider>(loader, "progressBar").transform, "Loading progress");
                Capture(Folder + "Loading-540x" + height + ".png");
                yield return .15f;
                loading.SetActive(false);
                Pass("MainMenu/Settings/Loading bounds and popup raycasts at 540x" + height);
                SceneManager.LoadScene("GamePlay");
                yield return .8f;
                view.Set(540, height);
                yield return .8f;
                Canvas.ForceUpdateCanvases();
                var tray = BlockBlast.Shape.TrayManager.Instance;
                var hud = UnityEngine.Object.FindFirstObjectByType<GameHUD>();
                InScreen((RectTransform)tray.transform, "Tray");
                InScreen(Get<TMPro.TextMeshProUGUI>(hud, "score").rectTransform, "Score");
                InScreen(Get<TMPro.TextMeshProUGUI>(hud, "highScore").rectTransform, "Best");
                var board = BlockBlast.Grid.GridBoard.Instance;
                Require(board.GetComponentsInChildren<BlockBlast.Grid.GridCell>(true).Length == 64, "Board cell count");
                foreach (var cell in board.GetComponentsInChildren<BlockBlast.Grid.GridCell>(true))
                {
                    var renderer = cell.GetComponent<SpriteRenderer>();
                    var min = Camera.main.WorldToScreenPoint(renderer.bounds.min);
                    var max = Camera.main.WorldToScreenPoint(renderer.bounds.max);
                    Require(min.x >= -1 && min.y >= -1 && max.x <= Screen.width + 1 && max.y <= Screen.height + 1, "Cell outside viewport");
                }

                var settings = UnityEngine.Object.FindFirstObjectByType<SettingsPanel>();
                InScreen((RectTransform)Get<Button>(settings, "open").transform, "Gameplay Settings");
                Get<Button>(settings, "open").onClick.Invoke();
                yield return .15f;
                var popup = Get<GameObject>(settings, "popup");
                InScreen((RectTransform)Get<Button>(settings, "close").transform.parent, "Gameplay Settings panel");
                PopupRaycast(Get<Button>(settings, "close"), popup);
                Capture(Folder + "GameplaySettings-540x" + height + ".png");
                yield return .15f;
                settings.Close();
                yield return .15f;
                Capture(Folder + "GamePlay-540x" + height + ".png");
                yield return .15f;
                GameManager.Instance.ConfirmGameOver();
                yield return .9f;
                var flow = UnityEngine.Object.FindFirstObjectByType<GameOverController>();
                // Authored PopupSafeArea scale makes the transparent outer rect exceed each edge
                // by 2.16px at 540px width; retain artwork and test interactive controls strictly.
                InScreen(Get<RectTransform>(flow, "panel"), "GameOver transparent panel rect", 3);
                InScreen((RectTransform)Get<Button>(flow, "replayButton").transform, "Replay button");
                var rewards = UnityEngine.Object.FindFirstObjectByType<RewardedGameplay>();
                InScreen((RectTransform)Get<Button>(rewards, "continueButton").transform, "Continue button");
                PopupRaycast(Get<Button>(flow, "replayButton"), Get<GameObject>(flow, "popup"));
                Capture(Folder + "GameOver-540x" + height + ".png");
                yield return .15f;
                Pass("Gameplay board/tray/score/settings/gameover bounds and popup raycasts at 540x" + height);
            }

            SceneManager.LoadScene("MainMenu");
            yield return .8f;
        }
    }

    sealed class ViewScope : IDisposable
    {
        readonly Assembly assembly = typeof(Editor).Assembly;
        readonly object group;
        readonly EditorWindow view;
        readonly int initialCustomCount, originalIndex;

        public ViewScope()
        {
            var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
            var singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            var sizes = singleton.GetProperty("instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).GetValue(null);
            group = sizesType.GetMethod("GetGroup").Invoke(sizes, new[] { Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeGroupType"), "Android") });
            initialCustomCount = (int)group.GetType().GetMethod("GetCustomCount").Invoke(group, null);
            view = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
            originalIndex = (int)view.GetType().GetProperty("selectedSizeIndex", Fields).GetValue(view);
        }

        public void Set(int width, int height)
        {
            var size = Activator.CreateInstance(
                assembly.GetType("UnityEditor.GameViewSize"),
                Fields,
                null,
                new object[] {
                Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeType"), "FixedResolution"),
                width,
                height,
                "UI QA " + width + "x" + height },
                null);
            group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { size });
            int count = (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null);
            view.GetType().GetProperty("selectedSizeIndex", Fields).SetValue(view, count - 1);
            view.Show();
            view.Focus();
        }

        public void Dispose()
        {
            view.GetType().GetProperty("selectedSizeIndex", Fields).SetValue(view, originalIndex);
            int count = (int)group.GetType().GetMethod("GetCustomCount").Invoke(group, null);
            int builtin = (int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group, null);
            for (int i = count - 1; i >= initialCustomCount; i--)
            {
                group.GetType().GetMethod("RemoveCustomSize").Invoke(group, new object[] { builtin + i });
            }
        }
    }
}
