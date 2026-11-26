using System.Collections.Generic;
using UnityEngine;

namespace BlockBlast.Grid
{
    // Evaluates a prepared virtual board; owns only read-only results, never live occupancy or views.
    internal sealed class CompletedLinePreview
    {
        internal IReadOnlyList<int> Rows { get; }
        internal IReadOnlyList<int> Columns { get; }

        internal CompletedLinePreview(bool[,] virtualBoard, List<Vector2Int> footprint)
        {
            int rows = virtualBoard.GetLength(0), columns = virtualBoard.GetLength(1);
            List<int> fullRows = new List<int>();
            List<int> fullCols = new List<int>();
            for (int r = 0; r < rows; r++)
            {
                bool isFull = true;
                for (int c = 0; c < columns; c++)
                {
                    if (!virtualBoard[r, c])
                    {
                        isFull = false;
                        break;
                    }
                }

                if (isFull && footprint.Exists(pos => pos.x == r))
                {
                    fullRows.Add(r);
                }
            }

            for (int c = 0; c < columns; c++)
            {
                bool isFull = true;
                for (int r = 0; r < rows; r++)
                {
                    if (!virtualBoard[r, c])
                    {
                        isFull = false;
                        break;
                    }
                }

                if (isFull && footprint.Exists(pos => pos.y == c))
                {
                    fullCols.Add(c);
                }
            }

            Rows = fullRows.AsReadOnly();
            Columns = fullCols.AsReadOnly();
        }
    }
}
