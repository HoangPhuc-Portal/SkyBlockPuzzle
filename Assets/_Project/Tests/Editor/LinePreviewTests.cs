using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// The test assembly cannot reference Unity's predefined runtime assembly directly.
public sealed class LinePreviewTests
{
    private const int Size = 8;
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private GameObject root;
    private Component board;
    private Component[,] cells;
    private GameObject[,] glows;
    private MethodInfo simulate, clear;
    private FieldInfo occupancy;

    [SetUp]
    public void CreateIsolatedBoard()
    {
        root = new GameObject("Isolated line preview test");
        root.SetActive(false);
        var boardType = Type.GetType("BlockBlast.Grid.GridBoard, Assembly-CSharp", true);
        var cellType = Type.GetType("BlockBlast.Grid.GridCell, Assembly-CSharp", true);
        board = root.AddComponent(boardType);
        cells = new Component[Size, Size];
        glows = new GameObject[Size, Size];
        var grid = Array.CreateInstance(cellType, Size, Size);
        occupancy = cellType.GetField("localOccupied", Private);
        simulate = boardType.GetMethod("SimulateAndHighlightLines", Private);
        clear = boardType.GetMethod("ClearPreviewAndHighlights");
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                var go = new GameObject("Cell");
                go.transform.SetParent(root.transform, false);
                var cell = go.AddComponent(cellType);
                cellType.GetMethod("Init").Invoke(cell, new object[] { r, c });
                var glow = new GameObject("Highlight");
                glow.transform.SetParent(go.transform, false);
                glow.SetActive(false);
                cellType.GetField("highlightGlowVisual", Private).SetValue(cell, glow);
                cells[r, c] = cell;
                glows[r, c] = glow;
                grid.SetValue(cell, r, c);
            }
        }

        boardType.GetField("grid", Private).SetValue(board, grid);
    }

    [TearDown]
    public void DestroyIsolatedBoard()
    {
        if (root != null)
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void MissingCellHighlightsEntireTouchedAxis(bool column)
    {
        var state = new bool[Size, Size];
        for (int i = 0; i < Size; i++)
        {
            state[column ? i : 2, column ? 2 : i] = i != 4;
        }

        var footprint = new List<Vector2Int> { column ? new Vector2Int(4, 2) : new Vector2Int(2, 4) };
        Verify(state, footprint, Size);
    }

    [Test]
    public void CrossingLinesHighlightIntersectionOnce()
    {
        var state = new bool[Size, Size];
        for (int i = 0; i < Size; i++)
        {
            state[3, i] = i != 5;
            state[i, 5] = i != 3;
        }

        Verify(state, new List<Vector2Int> { new Vector2Int(3, 5) }, 15);
    }

    [Test]
    public void MultipleRowsAndColumnsHighlightTheirUnion()
    {
        var state = new bool[Size, Size];
        for (int i = 0; i < Size; i++)
        {
            state[2, i] = state[3, i] = i != 4 && i != 5;
            state[i, 4] = state[i, 5] = i != 2 && i != 3;
        }

        Verify(state, new List<Vector2Int>
        {
            new Vector2Int(2, 4), new Vector2Int(2, 5),
            new Vector2Int(3, 4), new Vector2Int(3, 5)
        }, 28);
    }

    [Test]
    public void ExistingFullLineNotTouchedByPieceIsNotPreviewed()
    {
        var state = new bool[Size, Size];
        for (int c = 0; c < Size; c++)
        {
            state[0, c] = true;
        }

        Verify(state, new List<Vector2Int> { new Vector2Int(7, 7) }, 0);
    }

    [Test]
    public void EmptyFootprintDoesNotHighlightEvenOnFullBoard()
    {
        var state = new bool[Size, Size];
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                state[r, c] = true;
            }
        }

        Verify(state, new List<Vector2Int>(), 0);
    }

    [Test]
    public void SeededBoardSnapshotsPreserveOccupancyAndCleanUpHighlights()
    {
        var random = new System.Random(5303);
        for (int sample = 0; sample < 160; sample++)
        {
            var state = new bool[Size, Size];
            var footprint = new List<Vector2Int>();
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    state[r, c] = random.NextDouble() < .6;
                }
            }

            int row = random.Next(Size), gap = random.Next(Size);
            for (int c = 0; c < Size; c++)
            {
                state[row, c] = c != gap;
            }

            footprint.Add(new Vector2Int(row, gap));
            if (sample % 2 == 0)
            {
                for (int r = 0; r < Size; r++)
                {
                    state[r, gap] = r != row;
                }
            }

            Verify(state, footprint, ExpectedCells(state, footprint).Count);
        }
    }

    private void Verify(bool[,] state, List<Vector2Int> footprint, int expectedCount)
    {
        var expected = ExpectedCells(state, footprint);
        Assert.That(expected.Count, Is.EqualTo(expectedCount));
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                occupancy.SetValue(cells[r, c], state[r, c]);
            }
        }

        simulate.Invoke(board, new object[] { footprint });
        var highlighted = (IList)board.GetType().GetField("currentHighlightedLineCells", Private).GetValue(board);
        Assert.That(highlighted.Count, Is.EqualTo(expectedCount), "Highlight cells must be deduplicated.");
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                Assert.That(glows[r, c].activeSelf, Is.EqualTo(expected.Contains(new Vector2Int(r, c))));
                Assert.That((bool)occupancy.GetValue(cells[r, c]), Is.EqualTo(state[r, c]), "Preview must never commit occupancy.");
            }
        }

        clear.Invoke(board, null);
        Assert.That(highlighted.Count, Is.Zero);
        foreach (var glow in glows)
        {
            Assert.That(glow.activeSelf, Is.False);
        }
    }

    private static HashSet<Vector2Int> ExpectedCells(bool[,] state, List<Vector2Int> footprint)
    {
        var added = new HashSet<Vector2Int>(footprint);
        var result = new HashSet<Vector2Int>();
        for (int axis = 0; axis < 2; axis++)
        {
            for (int line = 0; line < Size; line++)
            {
                var positions = new List<Vector2Int>();
                bool complete = true, touched = false;
                for (int i = 0; i < Size; i++)
                {
                    var p = axis == 0 ? new Vector2Int(line, i) : new Vector2Int(i, line);
                    positions.Add(p);
                    complete &= state[p.x, p.y] || added.Contains(p);
                    touched |= added.Contains(p);
                }

                if (complete && touched)
                {
                    result.UnionWith(positions);
                }
            }
        }

        return result;
    }
}
