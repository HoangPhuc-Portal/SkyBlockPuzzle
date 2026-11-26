using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class CompletedLinePreviewTests
{
    private const BindingFlags Internal = BindingFlags.Instance | BindingFlags.NonPublic;

    private static object Evaluate(bool[,] virtualBoard, List<Vector2Int> footprint)
    {
        var type = Type.GetType("BlockBlast.Grid.CompletedLinePreview, Assembly-CSharp", true);
        return Activator.CreateInstance(type, Internal, null, new object[] { virtualBoard, footprint }, null);
    }

    private static IList<int> Lines(object result, string property)
    {
        return (IList<int>)result.GetType().GetProperty(property, Internal).GetValue(result);
    }

    [Test]
    public void ResultsAreReadOnlyAndDoNotFollowInputMutation()
    {
        var board = new bool[8, 8];
        for (int c = 0; c < 8; c++)
        {
            board[2, c] = true;
        }

        var footprint = new List<Vector2Int> { new Vector2Int(2, 3) };
        var result = Evaluate(board, footprint);
        var rows = Lines(result, "Rows");
        var columns = Lines(result, "Columns");
        CollectionAssert.AreEqual(new[] { 2 }, rows);
        Assert.That(columns, Is.Empty);
        Assert.That(rows.IsReadOnly && columns.IsReadOnly, Is.True);
        Assert.Throws<NotSupportedException>(() => rows.Add(7));
        Assert.Throws<NotSupportedException>(() => columns.Add(7));

        Array.Clear(board, 0, board.Length);
        footprint.Clear();
        CollectionAssert.AreEqual(new[] { 2 }, rows);
        Assert.That(columns, Is.Empty);
    }

    [Test]
    public void AllTouchedLinesAreReturnedInAscendingOrderWithoutMutatingInputs()
    {
        var board = new bool[8, 8];
        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 8; c++)
            {
                board[r, c] = true;
            }
        }

        var before = (bool[,])board.Clone();
        var footprint = new List<Vector2Int>
        {
            new Vector2Int(7, 5), new Vector2Int(2, 1), new Vector2Int(7, 5)
        };
        var footprintBefore = footprint.ToArray();
        var result = Evaluate(board, footprint);
        CollectionAssert.AreEqual(new[] { 2, 7 }, Lines(result, "Rows"));
        CollectionAssert.AreEqual(new[] { 1, 5 }, Lines(result, "Columns"));
        CollectionAssert.AreEqual(before, board);
        CollectionAssert.AreEqual(footprintBefore, footprint);
    }

    [Test]
    public void EmptyVirtualBoardAndEmptyFootprintHaveNoCompletedLines()
    {
        var result = Evaluate(new bool[8, 8], new List<Vector2Int>());
        Assert.That(Lines(result, "Rows"), Is.Empty);
        Assert.That(Lines(result, "Columns"), Is.Empty);
    }

    [Test]
    public void IncompleteTouchedLinesAreNotReported()
    {
        var board = new bool[8, 8];
        board[4, 3] = true;
        var result = Evaluate(board, new List<Vector2Int> { new Vector2Int(4, 3) });
        Assert.That(Lines(result, "Rows"), Is.Empty);
        Assert.That(Lines(result, "Columns"), Is.Empty);
    }
}
