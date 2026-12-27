namespace HexaEngine.UI.Graphics
{
    /// <summary>
    /// A few non overlapping rectangles that have to be drawn again.
    /// </summary>
    internal sealed class DirtyRegion
    {
        private const int Capacity = 4;
        private readonly ClipRectangle[] areas = new ClipRectangle[Capacity];

        public int Count { get; private set; }

        public ClipRectangle this[int index] => areas[index];

        public void Clear()
        {
            Count = 0;
        }

        public void Add(ClipRectangle area)
        {
            if (IsEmpty(area))
            {
                return;
            }

            // Drawing a pixel twice would blend it twice, so overlapping areas are joined.
            int i = 0;
            while (i < Count)
            {
                if (Overlaps(areas[i], area))
                {
                    area = Union(area, areas[i]);
                    areas[i] = areas[--Count];
                    i = 0;
                }
                else
                {
                    i++;
                }
            }

            if (Count < Capacity)
            {
                areas[Count++] = area;
                return;
            }

            int best = 0;
            long bestGrowth = long.MaxValue;
            for (int j = 0; j < Count; j++)
            {
                long growth = Size(Union(areas[j], area)) - Size(areas[j]);
                if (growth < bestGrowth)
                {
                    best = j;
                    bestGrowth = growth;
                }
            }

            area = Union(area, areas[best]);
            areas[best] = areas[--Count];
            Add(area);
        }

        public bool Intersects(ClipRectangle other)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Overlaps(areas[i], other))
                {
                    return true;
                }
            }

            return false;
        }

        public static ClipRectangle Intersect(ClipRectangle a, ClipRectangle b)
        {
            int left = Math.Max(a.Left, b.Left);
            int top = Math.Max(a.Top, b.Top);
            int right = Math.Max(Math.Min(a.Right, b.Right), left);
            int bottom = Math.Max(Math.Min(a.Bottom, b.Bottom), top);
            return new ClipRectangle(left, top, right, bottom);
        }

        public static bool IsEmpty(ClipRectangle area)
        {
            return area.Right <= area.Left || area.Bottom <= area.Top;
        }

        private static bool Overlaps(ClipRectangle a, ClipRectangle b)
        {
            return a.Left < b.Right && b.Left < a.Right && a.Top < b.Bottom && b.Top < a.Bottom;
        }

        private static ClipRectangle Union(ClipRectangle a, ClipRectangle b)
        {
            return new ClipRectangle(Math.Min(a.Left, b.Left), Math.Min(a.Top, b.Top), Math.Max(a.Right, b.Right), Math.Max(a.Bottom, b.Bottom));
        }

        private static long Size(ClipRectangle area)
        {
            return (long)(area.Right - area.Left) * (area.Bottom - area.Top);
        }
    }
}
