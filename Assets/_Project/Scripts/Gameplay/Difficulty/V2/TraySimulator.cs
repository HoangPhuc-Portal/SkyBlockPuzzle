using System;
using System.Diagnostics;

namespace SkyBlock.Difficulty
{
    public enum ViabilityLevel { None, One, Two, All3 }

    public struct VariantHand
    {
        public int First, Second, Third;

        public VariantHand(int first, int second, int third)
        {
            First = first; Second = second; Third = third;
        }

        public int this[int index]
        {
            get => index == 0 ? First : index == 1 ? Second : Third;
            set
            {
                if (index == 0) First = value;
                else if (index == 1) Second = value;
                else Third = value;
            }
        }
    }

    public readonly struct ProvenMove
    {
        public readonly int Slot;
        public readonly Placement Position;
        internal ProvenMove(int slot, Placement position) { Slot = slot; Position = position; }
    }

    public struct SimulationProof
    {
        public ViabilityLevel Level;
        public int Solutions, ClearOpportunity, Nodes, MinPostIsolatedHoles;
        public bool IncompleteSearch;
        internal ProvenMove first, second, third;
        public ProvenMove Move(int step) => step == 0 ? first : step == 1 ? second : third;
    }

    public sealed class TraySimulator
    {
        private readonly ShapeCatalog catalog;
        private readonly ProvenMove[] path = new ProvenMove[3];
        private VariantHand hand;
        private int nodeLimit, solutionCap;
        private long deadline;
        private bool prioritizeClear;
        private SimulationProof result;

        public TraySimulator(ShapeCatalog catalog) => this.catalog = catalog;

        public SimulationProof Check(BitBoard board, VariantHand candidate, int nodes, int solutions,
            long deadlineTicks = long.MaxValue, bool prioritizeLineClear = false)
        {
            result = new SimulationProof { MinPostIsolatedHoles = int.MaxValue };
            hand = candidate;
            nodeLimit = nodes;
            solutionCap = solutions;
            deadline = deadlineTicks;
            prioritizeClear = prioritizeLineClear;
            if (nodes > 0 && Stopwatch.GetTimestamp() < deadline)
                Search(board, 0, 0, 0);
            else
                result.IncompleteSearch = true;
            if (result.MinPostIsolatedHoles == int.MaxValue) result.MinPostIsolatedHoles = 0;
            return result;
        }

        private bool Search(BitBoard board, int used, int depth, int cleared)
        {
            if (depth == 3)
            {
                result.Solutions++;
                int holes = CountIsolatedHoles(board.Occupied);
                if (holes < result.MinPostIsolatedHoles) result.MinPostIsolatedHoles = holes;
            }

            if (depth > (int)result.Level || (depth == (int)result.Level && cleared > result.ClearOpportunity))
            {
                result.Level = (ViabilityLevel)depth;
                result.ClearOpportunity = cleared;
                if (depth > 0) result.first = path[0];
                if (depth > 1) result.second = path[1];
                if (depth > 2) result.third = path[2];
            }

            if (depth == 3) return result.Solutions >= solutionCap;
            for (int slot = 0; slot < 3; slot++)
            {
                if ((used & (1 << slot)) != 0 || DuplicateSlot(slot, used)) continue;
                var positions = catalog.Variants[hand[slot]].Positions;
                int passes = prioritizeClear ? 2 : 1;
                for (int pass = 0; pass < passes; pass++)
                    foreach (var position in positions)
                    {
                        if (result.Nodes >= nodeLimit ||
                            ((result.Nodes & 31) == 0 && Stopwatch.GetTimestamp() >= deadline))
                        {
                            result.IncompleteSearch = true;
                            return true;
                        }
                        result.Nodes++;
                        if (!board.TryPlace(position.Mask, out var next, out int lines) ||
                            (prioritizeClear && (pass == 0) != (lines > 0)))
                            continue;
                        path[depth] = new ProvenMove(slot, position);
                        if (Search(next, used | (1 << slot), depth + 1, cleared + lines)) return true;
                    }
            }
            return false;
        }

        private static int CountIsolatedHoles(ulong occupied)
        {
            ulong notLeft = ~0x0101010101010101UL;
            ulong notRight = ~0x8080808080808080UL;
            ulong empty = ~occupied;
            ulong hasNeighbor =
                ((empty << 1) & notLeft) |
                ((empty >> 1) & notRight) |
                (empty << 8) |
                (empty >> 8);
            return BitBoard.Count(empty & ~hasNeighbor);
        }

        private bool DuplicateSlot(int slot, int used)
        {
            for (int i = 0; i < slot; i++)
                if ((used & (1 << i)) == 0 && hand[i] == hand[slot]) return true;
            return false;
        }
    }
}
