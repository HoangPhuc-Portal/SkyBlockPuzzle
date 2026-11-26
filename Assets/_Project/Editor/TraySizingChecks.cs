using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BlockBlast.Data;
using BlockBlast.Managers;
using BlockBlast.Shape;
using BlockBlast.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Explicit Play Mode QA. Test pieces never register with the live hand or place on the board.
public static class TraySizingChecks
{
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

    public static void CheckDraggedCells(DraggableShape piece)
    {
        var canvas = piece.GetComponentInParent<Canvas>();
        var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        var board = BlockBlast.Grid.GridBoard.Instance;
        float half = board.CellSize * .5f;
        float boardPixels = Vector2.Distance(Camera.main.WorldToScreenPoint(board.transform.position - Vector3.right * half),
            Camera.main.WorldToScreenPoint(board.transform.position + Vector3.right * half));
        float fill = (float)typeof(DraggableShape).GetField("tileFillRatio", Fields).GetValue(piece);
        float expected = boardPixels * fill * piece.GetComponent<PieceView>().Theme.dragScale;
        foreach (var image in piece.GetComponentsInChildren<Image>().Where(i => i.transform != piece.transform))
        {
            var corners = new Vector3[4];
            image.rectTransform.GetWorldCorners(corners);
            float width = Vector2.Distance(RectTransformUtility.WorldToScreenPoint(camera, corners[0]), RectTransformUtility.WorldToScreenPoint(camera, corners[3]));
            float height = Vector2.Distance(RectTransformUtility.WorldToScreenPoint(camera, corners[0]), RectTransformUtility.WorldToScreenPoint(camera, corners[1]));
            Check(Mathf.Abs(width - expected) < .15f && Mathf.Abs(height - expected) < .15f,
                "Dragged cell does not match board size: " + piece.ShapeData.Key + " " + width + "x" + height + " expected " + expected);
        }
    }

    public static string Measure(string label, bool requireUniform)
    {
        if (!EditorApplication.isPlaying)
        {
            throw new InvalidOperationException("Enter Play Mode on Gameplay first.");
        }

        var tray = TrayManager.Instance;
        var slots = (Transform[])typeof(TrayManager).GetField("slots", Fields).GetValue(tray);
        var prefab = (DraggableShape)typeof(TrayManager).GetField("shapePrefab", Fields).GetValue(tray);
        var sources = (List<ShapeData>)typeof(TrayManager).GetField("availableShapes", Fields).GetValue(tray);
        var variants = sources.Where(s => s != null && s.IsValid).SelectMany(s => s.Variants()).ToArray();
        var random = UnityEngine.Random.state;
        int score = GameManager.Instance.CurrentScore, record = GameManager.Instance.HighScore;
        int occupied = BlockBlast.Grid.GridBoard.Instance.GetComponentsInChildren<BlockBlast.Grid.GridCell>().Count(c => c.IsOccupied);
        var rows = new List<object>();
        var widths = new List<float>();
        var heights = new List<float>();
        int paletteCases = 0;
        DraggableShape piece = null;
        try
        {
            Canvas.ForceUpdateCanvases();
            for (int slotIndex = 0; slotIndex < slots.Length; slotIndex++)
            {
                var slot = (RectTransform)slots[slotIndex];
                foreach (var variant in variants)
                {
                    piece = UnityEngine.Object.Instantiate(prefab, slot);
                    piece.GetComponent<CanvasGroup>().alpha = 0;
                    piece.SetupRuntime(variant);
                    var images = piece.GetComponentsInChildren<Image>().Where(i => i.transform != piece.transform).ToArray();
                    Check(images.Length == variant.Cells.Count, "Wrong tile count: " + variant.Source.name);
                    Check(piece.ShapeData == variant, "Orientation rerolled during layout");
                    var view = piece.GetComponent<PieceView>();
                    var canvas = piece.GetComponentInParent<Canvas>();
                    var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                    bool fits = true;
                    float width = 0, height = 0;
                    for (int palette = 0; palette < view.Theme.blockSprites.Length; palette++)
                    {
                        view.Appearance(palette, false, false);
                        paletteCases++;
                        foreach (var image in images)
                        {
                            var corners = new Vector3[4];
                            image.rectTransform.GetWorldCorners(corners);
                            width = Vector2.Distance(RectTransformUtility.WorldToScreenPoint(camera, corners[0]), RectTransformUtility.WorldToScreenPoint(camera, corners[3]));
                            height = Vector2.Distance(RectTransformUtility.WorldToScreenPoint(camera, corners[0]), RectTransformUtility.WorldToScreenPoint(camera, corners[1]));
                            Check(width > 0 && height > 0, "Nonpositive tile size");
                            widths.Add(width);
                            heights.Add(height);
                            foreach (var corner in corners)
                            {
                                var local = slot.InverseTransformPoint(corner);
                                fits &= local.x >= slot.rect.xMin - .01f && local.x <= slot.rect.xMax + .01f &&
                                    local.y >= slot.rect.yMin - .01f && local.y <= slot.rect.yMax + .01f;
                            }
                        }
                    }

                    Check(fits, "Piece exceeds slot: " + variant.Source.name + " rotation " + variant.Rotation);
                    rows.Add(new { shape = variant.Source.name, rotation = variant.Rotation, key = variant.Key,
                        slot = slotIndex, rows = variant.rows, columns = variant.columns, cells = images.Length, width, height, fits });
                    UnityEngine.Object.DestroyImmediate(piece.gameObject);
                    piece = null;
                }
            }

            float minWidth = widths.Min(), maxWidth = widths.Max(), minHeight = heights.Min(), maxHeight = heights.Max();
            bool uniform = maxWidth - minWidth < .05f && maxHeight - minHeight < .05f;
            bool square = widths.Zip(heights, (w, h) => Mathf.Abs(w - h)).Max() < .05f;
            Check(GameManager.Instance.CurrentScore == score && GameManager.Instance.HighScore == record, "Sizing changed score/record");
            Check(BlockBlast.Grid.GridBoard.Instance.GetComponentsInChildren<BlockBlast.Grid.GridCell>().Count(c => c.IsOccupied) == occupied, "Sizing changed occupancy");
            var result = new { screen = new[] { Screen.width, Screen.height }, sourceCount = sources.Count,
                orientationCount = variants.Length, slotCount = slots.Length, geometryCases = rows.Count, paletteCases,
                minWidth, maxWidth, minHeight, maxHeight, uniform, square, rows };
            Directory.CreateDirectory("docs/ui/tray-size-fix");
            File.WriteAllText("docs/ui/tray-size-fix/" + label + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented));
            if (requireUniform)
            {
                Check(uniform, "Tile size varies by shape, rotation or slot");
                Check(square, "Parent scaling distorts square tiles");
            }

            return (requireUniform ? "PASS" : "BASELINE") + ": " + sources.Count + " shapes / " + variants.Length +
                " orientations / " + rows.Count + " slot cases / " + paletteCases + " palette cases; width " +
                minWidth.ToString("F3") + ".." + maxWidth.ToString("F3") + "; height " + minHeight.ToString("F3") + ".." + maxHeight.ToString("F3") +
                "; uniform=" + uniform + "; square=" + square;
        }
        finally
        {
            if (piece != null)
            {
                UnityEngine.Object.DestroyImmediate(piece.gameObject);
            }

            UnityEngine.Random.state = random;
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
