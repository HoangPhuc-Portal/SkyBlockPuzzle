using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BlockBlast.Data;
using BlockBlast.Grid;
using BlockBlast.Managers;
using BlockBlast.Shape;
using BlockBlast.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Explicit runtime-input QA. Configuration is cloned; authored assets are never edited.
public static class MobileDragPlayChecks
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    const string RecordKey = "BlockBlast_HighScore";
    const string Output = "docs/ui/mobile-drag/";
    static IEnumerator routine;
    static double deadline, next;
    static UITheme theme;
    static bool hadRecord, background;
    static bool readOnlyRecord;
    static int record, tested;
    static float timeScale;
    static UnityEngine.Random.State random;
    static readonly List<string> passed = new List<string>();

    static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, Private).GetValue(target);
    static GridBoard Board => GridBoard.Instance;
    static GridCell[] Cells => Board.GetComponentsInChildren<GridCell>();
    static HashSet<Vector2Int> Occupied => new HashSet<Vector2Int>(Cells.Where(c => c.IsOccupied).Select(c => new Vector2Int(c.Row, c.Col)));
    static Camera UICamera(DraggableShape p)
    {
        var canvas = p.GetComponentInParent<Canvas>();
        return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    static Vector2 Center(DraggableShape p) => RectTransformUtility.WorldToScreenPoint(UICamera(p), p.transform.position);
    static Vector2 Offset(DraggableShape p) => (Vector2)typeof(DraggableShape).GetMethod("GetDragScreenOffset", Private).Invoke(p, null);
    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    [MenuItem("Block Blast/Tests/Run Mobile Drag Play Checks")]
    public static void Run() => Start(false);

    public static void RunReadOnlyRecord() => Start(true);

    static void Start(bool protectRecord)
    {
        Check(EditorApplication.isPlaying, "Enter Play Mode first");
        if (routine != null) return;
        Check(!protectRecord || PlayerPrefs.GetInt(RecordKey, 0) >= 341, "Read-only Play checks require an existing record >= 341; use isolated checks otherwise");
        readOnlyRecord = protectRecord;
        hadRecord = PlayerPrefs.HasKey(RecordKey);
        record = PlayerPrefs.GetInt(RecordKey);
        random = UnityEngine.Random.state;
        background = Application.runInBackground;
        timeScale = Time.timeScale;
        Application.runInBackground = true;
        EditorApplication.isPaused = false;
        passed.Clear();
        tested = 0;
        routine = Exercise();
        next = 0;
        deadline = EditorApplication.timeSinceStartup + 180;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        try
        {
            Check(EditorApplication.isPlaying && EditorApplication.timeSinceStartup < deadline, "Play stopped / timeout");
            if (EditorApplication.timeSinceStartup < next) return;
            if (!routine.MoveNext()) { Finish(null); return; }
            next = EditorApplication.timeSinceStartup + (routine.Current is float ? (float)routine.Current : 0);
        }
        catch (Exception error) { Finish(error.ToString()); }
    }

    static void Finish(string error)
    {
        EditorApplication.update -= Tick;
        (routine as IDisposable)?.Dispose();
        routine = null;
        if (readOnlyRecord)
        {
            if (PlayerPrefs.HasKey(RecordKey) != hadRecord || PlayerPrefs.GetInt(RecordKey) != record)
                error = error ?? "Saved BEST changed during read-only test";
        }
        else
        {
            if (hadRecord) PlayerPrefs.SetInt(RecordKey, record);
            else PlayerPrefs.DeleteKey(RecordKey);
            PlayerPrefs.Save();
        }
        UnityEngine.Random.state = random;
        Time.timeScale = timeScale;
        Application.runInBackground = background;
        var result = new { status = error == null ? "PASS" : "FAIL", width = Screen.width, height = Screen.height,
            orientations = tested, groups = passed.ToArray(), error, savedRecord = PlayerPrefs.GetInt(RecordKey) };
        Directory.CreateDirectory(Output);
        File.WriteAllText(Output + "play-" + Screen.width + "x" + Screen.height + ".json",
            Newtonsoft.Json.JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented));
        if (error == null) Debug.Log("PASS: Mobile drag " + tested + " orientations; " + string.Join("; ", passed));
        else Debug.LogError("Mobile drag FAIL: " + error);
        if (EditorApplication.isPlaying) SceneManager.LoadScene("GamePlay");
        if (theme != null) UnityEngine.Object.DestroyImmediate(theme);
        theme = null;
    }

    static DraggableShape Fresh(ShapeRuntimeData variant)
    {
        TrayManager.Instance.ClearHand();
        Board.ResetBoard();
        GameManager.Instance.ResetRound();
        GameManager.Instance.UnlockNewRound();
        TrayManager.Instance.SpawnNewHand();
        var p = TrayManager.Instance.Pieces[0];
        p.GetComponent<PieceView>().Configure(theme);
        typeof(DraggableShape).GetProperty("ShapeData").SetValue(p, variant);
        typeof(DraggableShape).GetMethod("BuildVisualShape", Private).Invoke(p, null);
        p.RefreshPlacementAvailability();
        return p;
    }

    static PointerEventData Begin(DraggableShape p, int id = -1)
    {
        var press = Center(p);
        var pointer = new PointerEventData(EventSystem.current) { pointerId = id, position = press, pressPosition = press };
        p.OnInitializePotentialDrag(pointer);
        Check(!pointer.useDragThreshold, "Global EventSystem threshold was not bypassed locally");
        pointer.position += Vector2.right * (theme.dragStartThreshold + 1);
        p.OnBeginDrag(pointer);
        Check(Field<bool>(p, "isDragging"), "Threshold crossing did not start drag");
        return pointer;
    }

    static IEnumerable<float> Lifted(DraggableShape p)
    {
        double end = EditorApplication.timeSinceStartup + 3;
        while (Field<Coroutine>(p, "motion") != null)
        {
            Check(EditorApplication.timeSinceStartup < end, "Lift did not settle");
            yield return .01f;
        }
        yield return .02f;
        Check(Field<bool>(p, "isDragging"), "Drag cancelled unexpectedly");
        TraySizingChecks.CheckDraggedCells(p);
    }

    static IEnumerable<float> Returned(DraggableShape p)
    {
        double end = EditorApplication.timeSinceStartup + 3;
        while (Field<bool>(p, "returning") || Field<Coroutine>(p, "motion") != null)
        {
            Check(EditorApplication.timeSinceStartup < end, "Return did not settle");
            yield return .01f;
        }
    }

    static Vector2 FingerFor(DraggableShape p, int row, int col)
    {
        var center = Board.CellPosition(row, col) + new Vector3(p.ShapeData.columns - 1, p.ShapeData.rows - 1) * Board.CellSize * .5f;
        return (Vector2)Camera.main.WorldToScreenPoint(center) - Offset(p);
    }

    // Independently derive the footprint from the rendered UI center, not from pointer input.
    static HashSet<Vector2Int> Footprint(DraggableShape p)
    {
        var ray = Camera.main.ScreenPointToRay(Center(p));
        var plane = new Plane(Vector3.forward, new Vector3(0, 0, Board.BoardZ));
        Check(plane.Raycast(ray, out float distance), "UI center cannot project onto board plane");
        var anchor = ray.GetPoint(distance) - new Vector3(p.ShapeData.columns - 1, p.ShapeData.rows - 1) * Board.CellSize * .5f;
        var relative = (anchor - Board.CellPosition(0, 0)) / Board.CellSize;
        var result = new HashSet<Vector2Int>();
        if (relative.x < -.5f || relative.y < -.5f || relative.x >= GridBoard.GRID_SIZE - .5f || relative.y >= GridBoard.GRID_SIZE - .5f) return result;
        int row = Mathf.RoundToInt(relative.y), col = Mathf.RoundToInt(relative.x);
        foreach (var cell in p.ShapeData.Cells)
        {
            var target = cell + new Vector2Int(row, col);
            if (target.x >= 0 && target.x < GridBoard.GRID_SIZE && target.y >= 0 && target.y < GridBoard.GRID_SIZE) result.Add(target);
        }
        return result;
    }

    static void PreviewMatches(DraggableShape p)
    {
        var preview = Field<List<GridCell>>(Board, "currentPreviewCells");
        Check(Footprint(p).SetEquals(preview.Select(c => new Vector2Int(c.Row, c.Col))), "Preview differs from displayed block center");
    }

    static void Clearance(DraggableShape p, PointerEventData pointer)
    {
        Check(Vector2.Distance(Center(p) - pointer.position, Offset(p)) < .25f, "Screen-space pointer offset drift");
        Check(Mathf.Abs(Bottom(p) - pointer.position.y - theme.dragOffset) < .25f, "Finger covers part of the lifted block");
    }

    static float Bottom(DraggableShape p)
    {
        float bottom = float.MaxValue;
        foreach (var image in p.GetComponentsInChildren<Image>().Where(i => i.transform != p.transform))
        {
            var corners = new Vector3[4];
            image.rectTransform.GetWorldCorners(corners);
            bottom = Mathf.Min(bottom, corners.Min(v => RectTransformUtility.WorldToScreenPoint(UICamera(p), v).y));
        }
        return bottom;
    }

    static IEnumerator Exercise()
    {
        SceneManager.LoadScene("GamePlay");
        yield return .5f;
        theme = UnityEngine.Object.Instantiate(TrayManager.Instance.Pieces[0].GetComponent<PieceView>().Theme);
        theme.dragFollowSpeed = 0;
        theme.dragStartThreshold = 12;
        var variants = ShapeLibraryRebuild.Load().SelectMany(s => s.Variants()).ToArray();
        var single = variants.First(v => v.Cells.Count == 1);
        int eventThreshold = EventSystem.current.pixelDragThreshold;
        var p = Fresh(single);
        var parent = p.transform.parent;
        var position = p.transform.position;
        var scale = p.transform.localScale;
        var tap = new PointerEventData(EventSystem.current) { pointerId = 4, pressPosition = Center(p), position = Center(p) };
        p.OnInitializePotentialDrag(tap);
        p.OnBeginDrag(tap);
        tap.position += Vector2.right * 5;
        p.OnDrag(tap);
        Check(!Field<bool>(p, "isDragging") && p.transform.parent == parent && p.transform.position == position, "Tap/jitter lifted block");
        p.OnEndDrag(tap);
        Check(!Field<bool>(p, "pendingDrag") && Occupied.Count == 0 && p.transform.localScale == scale, "Tap placed block or left state");
        Check(EventSystem.current.pixelDragThreshold == eventThreshold, "Changed shared EventSystem threshold");
        passed.Add("tap and sub-threshold movement leave Tray unchanged");

        foreach (var variant in variants)
        {
            p = Fresh(variant);
            position = p.transform.position;
            var pointer = Begin(p, tested % 2 == 0 ? -1 : 7);
            Check(Vector3.Distance(position, p.transform.position) < .001f, "Initial lift teleported");
            foreach (var delay in Lifted(p)) yield return delay;
            Clearance(p, pointer);
            foreach (var target in new[] { new Vector2Int(1, 1), new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(1, 2) })
            {
                pointer.position = FingerFor(p, target.x, target.y);
                p.OnDrag(pointer);
                Clearance(p, pointer);
                PreviewMatches(p);
            }
            var footprint = Footprint(p);
            Check(footprint.Count == variant.Cells.Count, "Test placement clipped shape");
            p.OnEndDrag(pointer);
            p.OnEndDrag(pointer);
            Check(Occupied.SetEquals(footprint), "Drop differs from last preview or duplicated placement");
            Check(GameManager.Instance.CurrentScore == variant.Cells.Count, "Placement changed scoring rule");
            tested++;
            yield return .01f;
        }
        passed.Add("all orientations: finger clearance, four directions, preview/drop equality and score; mouse/touch pointer IDs");

        p = Fresh(single);
        parent = p.transform.parent;
        position = p.transform.position;
        scale = p.transform.localScale;
        var outside = Begin(p);
        foreach (var delay in Lifted(p)) yield return delay;
        outside.position = FingerFor(p, 1, 1);
        p.OnDrag(outside);
        Check(Field<List<GridCell>>(Board, "currentPreviewCells").Count == 1, "Valid preview missing");
        var foreign = new PointerEventData(EventSystem.current) { pointerId = 99, position = Vector2.zero };
        var visible = Center(p);
        p.OnDrag(foreign); p.OnEndDrag(foreign);
        Check(Field<bool>(p, "isDragging") && Vector2.Distance(visible, Center(p)) < .01f, "Second touch stole drag");
        outside.position = new Vector2(-1000, -1000);
        p.OnDrag(outside);
        Check(Field<List<GridCell>>(Board, "currentPreviewCells").Count == 0 && Field<List<GridCell>>(Board, "currentHighlightedLineCells").Count == 0, "Outside left preview/highlight");
        p.OnEndDrag(outside);
        foreach (var delay in Returned(p)) yield return delay;
        Check(Occupied.Count == 0 && p.transform.parent == parent && Vector3.Distance(p.transform.position, position) < .001f && Vector3.Distance(p.transform.localScale, scale) < .001f, "Outside return drift");
        passed.Add("outside clears preview, return restores parent/position/scale; second touch ignored");

        theme.dragFollowSpeed = 25;
        p = Fresh(single);
        var smooth = Begin(p);
        Time.timeScale = 0;
        foreach (var delay in Lifted(p)) yield return delay;
        smooth.position = FingerFor(p, 2, 2);
        p.OnDrag(smooth);
        yield return .25f;
        PreviewMatches(p);
        var displayed = Footprint(p);
        Check(displayed.Count == 1, "Smoothed block did not reach board");
        smooth.position = FingerFor(p, 4, 2);
        p.OnDrag(smooth);
        yield return .02f;
        Check(Bottom(p) - smooth.position.y >= theme.dragOffset - .25f, "Fast upward finger overtook smoothed block");
        PreviewMatches(p);
        displayed = Footprint(p);
        Check(displayed.Count == 1, "Upward follow fixture invalid");
        smooth.position = FingerFor(p, 5, 5);
        p.OnDrag(smooth);
        PreviewMatches(p);
        Check(Footprint(p).SetEquals(displayed), "Smoothing jumped to unseen target");
        p.OnEndDrag(smooth);
        Check(Occupied.SetEquals(displayed), "Smoothed release committed pointer target rather than visible preview");
        Time.timeScale = timeScale;
        theme.dragFollowSpeed = 0;
        passed.Add("optional smoothing uses unscaled time, keeps clearance on fast upward moves and releases at visible preview without snapping to target");

        p = Fresh(single);
        var quick = Begin(p);
        var currentOffset = Center(p) - quick.position;
        quick.position = (Vector2)Camera.main.WorldToScreenPoint(Board.CellPosition(3, 3)) - currentOffset;
        p.OnDrag(quick);
        PreviewMatches(p);
        var quickFootprint = Footprint(p);
        Check(quickFootprint.Count == 1, "Rapid drag fixture invalid");
        p.OnEndDrag(quick);
        Check(Occupied.SetEquals(quickFootprint), "Rapid lift/release lost preview alignment");
        passed.Add("same-frame fast drag/release during lift commits visible footprint");

        p = Fresh(single);
        foreach (var c in Cells) if ((c.Row == 2 || c.Col == 3) && !(c.Row == 2 && c.Col == 3)) c.SetOccupied(true, Color.white, p.BlockSprite);
        var cross = Begin(p);
        foreach (var delay in Lifted(p)) yield return delay;
        cross.position = FingerFor(p, 2, 3);
        p.OnDrag(cross);
        PreviewMatches(p);
        Check(Field<List<GridCell>>(Board, "currentHighlightedLineCells").Count == 15, "Row and column not both highlighted");
        ScreenCapture.CaptureScreenshot(Output + "cross-preview-" + Screen.width + "x" + Screen.height + ".png");
        yield return .02f;
        cross.position = new Vector2(-1000, -1000);
        p.OnDrag(cross);
        Check(Field<List<GridCell>>(Board, "currentHighlightedLineCells").Count == 0, "Leaving valid clear kept highlight");
        cross.position = FingerFor(p, 2, 3);
        p.OnDrag(cross);
        p.OnEndDrag(cross);
        Check(Occupied.Count == 0 && GameManager.Instance.LastClearedLines == 2 && GameManager.Instance.CurrentScore == 341, "Cross clear/score changed");
        passed.Add("row+column highlight clears/reappears; release clears both, perfect-clear score remains 341");

        p = Fresh(single);
        var cancelled = Begin(p);
        p.SendMessage("OnApplicationPause", true);
        foreach (var delay in Returned(p)) yield return delay;
        Check(!Field<bool>(p, "isDragging") && !Field<bool>(p, "pendingDrag") && !Field<bool>(p, "returning") && Occupied.Count == 0, "Pause left drag active");
        passed.Add("application pause cancels drag without placement");
    }
}
