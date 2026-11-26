using System;

namespace SkyBlock.Difficulty
{
    public struct VariantMetrics
    {
        public int Legal, Possible;
        public bool CanClearLine;
        public float Contextual => 1f - Legal / (float)Math.Max(1, Possible);
    }

    public struct BoardMetrics
    {
        private const ulong NotLeftColumn = ~0x0101010101010101UL;
        private const ulong NotRightColumn = ~0x8080808080808080UL;

        public int Occupied, TotalLegal, ViableVariants, DeadCells, LargestEmptyRectangle, NearFullLines;
        public int EmptyComponents, TinyPocketCells, ClearCapableVariants;
        public float Fragmentation;
        public int Empty => 64 - Occupied;
        public float Occupancy => Occupied / 64f;
        public float DeadFraction => DeadCells / (float)Math.Max(1, Empty);

        public static BoardMetrics Measure(BitBoard board, ShapeCatalog catalog, VariantMetrics[] variants,
            int nearLineCells = 6, bool measureGeometry = true)
        {
            var result = new BoardMetrics { Occupied = BitBoard.Count(board.Occupied) };
            ulong nonSingleCovered = 0;
            for (int i = 0; i < catalog.VariantCount; i++)
            {
                var variant = catalog.Variants[i];
                var positions = variant.Positions;
                int legal = 0;
                bool clears = false;
                foreach (var position in positions)
                {
                    if (!board.CanPlace(position.Mask))
                        continue;
                    legal++;
                    if (!variant.IsSingle)
                        nonSingleCovered |= position.Mask;
                    if (variants != null && !clears)
                    {
                        BitBoard.ClearFullLines(board.Occupied | position.Mask, out int lines);
                        clears = lines > 0;
                    }
                }
                result.TotalLegal += legal;
                result.ViableVariants += legal > 0 ? 1 : 0;
                if (clears && !variant.IsSingle)
                    result.ClearCapableVariants++;
                if (variants != null)
                    variants[i] = new VariantMetrics { Legal = legal, Possible = positions.Length, CanClearLine = clears };
            }

            // Measure true dead cells (isolated holes unreachable by any multi-cell shape).
            // Never let Single (1x1) mask fragmentation to 0.
            result.DeadCells = catalog.HasNonSingle
                ? BitBoard.Count(~(board.Occupied | nonSingleCovered))
                : 0;

            if (measureGeometry)
            {
                ulong empty = ~board.Occupied;
                result.LargestEmptyRectangle = LargestRectangle(empty);
                for (int i = 0; i < BitBoard.Size; i++)
                {
                    int row = BitBoard.Count((board.Occupied >> (8 * i)) & 0xff);
                    int column = BitBoard.Count(board.Occupied & BitBoard.Column(i));
                    if (row >= nearLineCells && row < 8)
                        result.NearFullLines++;
                    if (column >= nearLineCells && column < 8)
                        result.NearFullLines++;
                }

                MeasureComponents(empty, out result.EmptyComponents, out result.TinyPocketCells);
                if (result.Empty > 0)
                {
                    float rectSplit = 1f - result.LargestEmptyRectangle / (float)result.Empty;
                    float pocketRatio = Math.Max(result.DeadCells, result.TinyPocketCells) / (float)result.Empty;
                    float compRatio = DdaMath.Clamp((result.EmptyComponents - 1) / 8f, 0f, 1f);
                    result.Fragmentation = DdaMath.Clamp(0.45f * rectSplit + 0.35f * pocketRatio + 0.20f * compRatio, 0f, 1f);
                }
            }
            return result;
        }

        public static bool CreatesDeadCells(BitBoard board, BitBoard after, ShapeCatalog catalog)
        {
            return Measure(after, catalog, null, measureGeometry: false).DeadCells >
                Measure(board, catalog, null, measureGeometry: false).DeadCells;
        }

        public static bool CanCreateDeadCells(BitBoard board, ShapeCatalog catalog, int variant, int deadBefore)
        {
            foreach (var p in catalog.Variants[variant].Positions)
                if (board.TryPlace(p.Mask, out var after, out _) &&
                    Measure(after, catalog, null, measureGeometry: false).DeadCells > deadBefore)
                    return true;
            return false;
        }

        private static void MeasureComponents(ulong empty, out int components, out int tinyPocketCells)
        {
            components = 0;
            tinyPocketCells = 0;
            ulong remaining = empty;
            while (remaining != 0)
            {
                ulong seed = remaining & (~remaining + 1);
                ulong comp = seed;
                while (true)
                {
                    ulong expanded = comp
                        | ((comp << 1) & NotLeftColumn)
                        | ((comp >> 1) & NotRightColumn)
                        | (comp << 8)
                        | (comp >> 8);
                    expanded &= remaining;
                    if (expanded == comp)
                        break;
                    comp = expanded;
                }
                remaining &= ~comp;
                components++;
                int area = BitBoard.Count(comp);
                if (area <= 2)
                    tinyPocketCells += area;
            }
        }

        private static int LargestRectangle(ulong empty)
        {
            int best = 0;
            for (int bottom = 0; bottom < 8; bottom++)
            {
                int columns = 255;
                for (int top = bottom; top < 8; top++)
                {
                    columns &= (int)(empty >> (8 * top)) & 255;
                    if (columns == 0)
                        break;
                    int width = 0;
                    for (int bits = columns; bits != 0; bits &= bits >> 1)
                        width++;
                    best = Math.Max(best, width * (top - bottom + 1));
                }
            }
            return best;
        }
    }
}
