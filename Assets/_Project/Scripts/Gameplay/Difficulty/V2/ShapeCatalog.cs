using System;
using System.Collections.Generic;

namespace SkyBlock.Difficulty
{
    public enum DifficultyTier { Easy, Medium, Hard }

    public readonly struct Placement
    {
        public readonly ulong Mask;
        public readonly int Row, Column;

        internal Placement(ulong mask, int row, int column)
        {
            Mask = mask;
            Row = row;
            Column = column;
        }
    }

    public sealed class ShapeDefinition
    {
        public readonly DifficultyTier Tier;
        public readonly float BaseWeight;
        public readonly ulong[] Patterns;

        public ShapeDefinition(DifficultyTier tier, ulong[] patterns, float weight = 1)
        {
            Tier = tier;
            Patterns = patterns ?? throw new ArgumentNullException(nameof(patterns));
            BaseWeight = !float.IsNaN(weight) && !float.IsInfinity(weight) && weight > 0 ? weight : 1;
        }
    }

    public sealed class ShapeVariant
    {
        public readonly int Source, Orientation, Width, Height, Cells, Concavity;
        public readonly float FillRatio, GeometricDifficulty;
        public readonly ulong Pattern;
        internal readonly Placement[] Positions;
        public int PositionCount => Positions.Length;
        public bool IsSingle => Cells == 1;
        public bool IsSmallNonSingle => Cells == 2 || Cells == 3;
        public Placement GetPosition(int index) => Positions[index];

        internal ShapeVariant(int source, int orientation, ulong pattern, int sourceOrientationCount)
        {
            Source = source;
            Orientation = orientation;
            Pattern = pattern;
            Cells = BitBoard.Count(pattern);
            int width = 0, height = 0, concavity = 0;
            for (int row = 0; row < BitBoard.Size; row++)
                for (int col = 0; col < BitBoard.Size; col++)
                    if (Contains(pattern, row, col))
                    {
                        width = Math.Max(width, col + 1);
                        height = Math.Max(height, row + 1);
                        for (int y = -1; y <= 1; y += 2)
                            for (int x = -1; x <= 1; x += 2)
                                if (Contains(pattern, row + y, col) && Contains(pattern, row, col + x) &&
                                    !Contains(pattern, row + y, col + x))
                                    concavity++;
                    }

            Width = width;
            Height = height;
            Concavity = concavity;
            int boundingArea = Math.Max(1, width * height);
            FillRatio = Cells / (float)boundingArea;

            // Multi-factor geometric difficulty: cells, bbox span, sparsity/concavity, low orientation symmetry.
            float cellScore = DdaMath.Clamp((Cells - 1) / 8f, 0f, 1f);
            float spanScore = DdaMath.Clamp((Math.Max(width, height) - 1) / 4f, 0f, 1f);
            float sparsityScore = 1f - FillRatio;
            float concavityScore = DdaMath.Clamp(concavity / 4f, 0f, 1f);
            float symmetryPenalty = sourceOrientationCount <= 1 ? 0.15f : sourceOrientationCount == 2 ? 0.08f : 0f;
            GeometricDifficulty = IsSingle
                ? 0f
                : DdaMath.Clamp(
                    0.35f * cellScore + 0.30f * spanScore + 0.20f * sparsityScore + 0.15f * concavityScore + symmetryPenalty * cellScore,
                    0f, 1f);

            Positions = new Placement[(9 - width) * (9 - height)];
            int index = 0;
            for (int row = 0; row <= BitBoard.Size - height; row++)
                for (int col = 0; col <= BitBoard.Size - width; col++)
                    Positions[index++] = new Placement(pattern << (8 * row + col), row, col);
        }

        private static bool Contains(ulong mask, int row, int col) =>
            (uint)row < 8 && (uint)col < 8 && (mask & (1UL << (8 * row + col))) != 0;
    }

    public sealed class ShapeCatalog
    {
        internal readonly ShapeDefinition[] Sources;
        internal readonly ShapeVariant[] Variants;
        internal readonly int[] Start, End;
        internal readonly int[] SmallestFirst;
        internal readonly int[] SourceOrientationCount;
        public int SourceCount => Sources.Length;
        public int VariantCount => Variants.Length;
        public bool HasSingle { get; }
        public bool HasNonSingle { get; }
        public ShapeVariant GetVariant(int index) => Variants[index];
        public ShapeDefinition GetSource(int index) => Sources[index];
        public int FirstVariant(int source) => Start[source];
        public int VariantEnd(int source) => End[source];
        public bool IsSingleSource(int source) => Start[source] < End[source] && Variants[Start[source]].IsSingle;

        public ShapeCatalog(ShapeDefinition[] sources)
        {
            Sources = sources ?? throw new ArgumentNullException(nameof(sources));
            Start = new int[sources.Length];
            End = new int[sources.Length];
            SourceOrientationCount = new int[sources.Length];
            var variants = new List<ShapeVariant>();
            var seen = new HashSet<ulong>();
            var uniqueMasks = new List<ulong>(4);
            var uniqueOrientations = new List<int>(4);
            for (int source = 0; source < sources.Length; source++)
            {
                Start[source] = variants.Count;
                seen.Clear();
                uniqueMasks.Clear();
                uniqueOrientations.Clear();
                var patterns = sources[source].Patterns;
                for (int orientation = 0; orientation < patterns.Length; orientation++)
                {
                    ulong mask = Normalize(patterns[orientation]);
                    if (mask == 0 || !seen.Add(mask))
                        continue;

                    uniqueMasks.Add(mask);
                    uniqueOrientations.Add(orientation);
                }

                SourceOrientationCount[source] = uniqueMasks.Count;
                for (int i = 0; i < uniqueMasks.Count; i++)
                {
                    var v = new ShapeVariant(source, uniqueOrientations[i], uniqueMasks[i], uniqueMasks.Count);
                    variants.Add(v);
                    HasSingle |= v.IsSingle;
                    HasNonSingle |= !v.IsSingle;
                }
                End[source] = variants.Count;
            }

            Variants = variants.ToArray();
            SmallestFirst = new int[Variants.Length];
            for (int i = 0; i < SmallestFirst.Length; i++)
                SmallestFirst[i] = i;
            Array.Sort(SmallestFirst, (a, b) =>
            {
                // Prefer non-single small shapes before Single (1x1) in fallback order.
                bool aSingle = Variants[a].IsSingle;
                bool bSingle = Variants[b].IsSingle;
                if (aSingle != bSingle) return aSingle ? 1 : -1;
                int size = Variants[a].Cells.CompareTo(Variants[b].Cells);
                return size != 0 ? size : a.CompareTo(b);
            });
        }

        public DifficultyTier Tier(int variant)
        {
            var tier = Sources[Variants[variant].Source].Tier;
            return (uint)tier <= 2 ? tier : DifficultyTier.Medium;
        }

        public float EffectiveShapeDifficulty(int variant, in VariantMetrics metrics)
        {
            var v = Variants[variant];
            float staticDiff = 0.5f * ((int)Tier(variant) / 2f) + 0.5f * v.GeometricDifficulty;
            return DdaMath.Clamp(0.45f * staticDiff + 0.55f * metrics.Contextual, 0f, 1f);
        }

        private static ulong Normalize(ulong mask)
        {
            if (mask == 0)
                return 0;
            while ((mask & 0xff) == 0)
                mask >>= 8;
            while ((mask & BitBoard.Column(0)) == 0)
                mask >>= 1;
            return mask;
        }
    }
}
