using System;

namespace BlockBlast.Managers
{
    // A calculation result, not a second owner of the round score or saved record.
    internal readonly struct PlacementScore
    {
        internal int Combo { get; }
        internal int NoClearTurns { get; }
        internal bool PerfectClear { get; }
        internal int Gain { get; }

        private PlacementScore(int combo, int noClearTurns, bool perfectClear, int gain)
        {
            Combo = combo;
            NoClearTurns = noClearTurns;
            PerfectClear = perfectClear;
            Gain = gain;
        }

        // GameManager keeps the input/count guards, state writes, persistence and event order.
        internal static PlacementScore Calculate(int cellCount, int lineCount, bool boardEmpty, int combo, int noClearTurns)
        {
            if (lineCount > 0)
            {
                combo = Math.Min(8, combo + 1);
                noClearTurns = 0;
            }
            else
            {
                noClearTurns = Math.Min(3, noClearTurns + 1);
                if (noClearTurns == 3)
                {
                    combo = 0;
                }
            }

            bool perfectClear = lineCount > 0 && boardEmpty;
            int gain = cellCount + 10 * lineCount * lineCount * combo + (perfectClear ? 300 : 0);
            return new PlacementScore(combo, noClearTurns, perfectClear, gain);
        }
    }
}
