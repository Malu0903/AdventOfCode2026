namespace AdventOfCode2026.Day02
{
    internal class WaypointComparer : IComparer<char>
    {
        private const string order = "rvbgyo";

        public int Compare(char x, char y)
        {
            // r r
            if (x == y)
                return 0;

            // r b
            if (order.IndexOf(x) < order.IndexOf(y))
                return -1;

            return 1;
        }
    }
}
