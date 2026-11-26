using System;

namespace SkyBlock.Difficulty
{
    public readonly struct BitBoard
    {
        public const int Size = 8;
        private const ulong FirstColumn = 0x0101010101010101UL;
        public readonly ulong Occupied;

        public BitBoard(ulong occupied) => Occupied = occupied;

        public bool CanPlace(ulong mask) => mask != 0 && (Occupied & mask) == 0;

        public bool TryPlace(ulong mask, out BitBoard next, out int cleared)
        {
            if (!CanPlace(mask))
            {
                next = this;
                cleared = 0;
                return false;
            }

            next = ClearFullLines(Occupied | mask, out cleared);
            return true;
        }

        public static BitBoard ClearFullLines(ulong occupancy, out int cleared)
        {
            // Reduce each row to its first bit and each column to its bottom bit.
            ulong rows = occupancy & (occupancy >> 1);
            rows &= rows >> 2;
            rows = (rows & (rows >> 4)) & FirstColumn;
            ulong columns = occupancy & (occupancy >> 8);
            columns &= columns >> 16;
            columns = (columns & (columns >> 32)) & 0xff;
            cleared = Count(rows) + Count(columns);
            return new BitBoard(occupancy & ~(rows * 0xff | columns * FirstColumn));
        }

        public static int Count(ulong bits)
        {
            bits -= (bits >> 1) & 0x5555555555555555UL;
            bits = (bits & 0x3333333333333333UL) + ((bits >> 2) & 0x3333333333333333UL);
            bits = (bits + (bits >> 4)) & 0x0f0f0f0f0f0f0f0fUL;
            return (int)(unchecked(bits * 0x0101010101010101UL) >> 56);
        }

        internal static ulong Column(int column) => FirstColumn << column;
    }
}
