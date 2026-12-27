namespace HexaEngine.UI
{
    using Hexa.NET.Mathematics;
    using HexaEngine.UI.Graphics;

    public partial class Window
    {
        private readonly DirtyRegion dirtyRegion = new();
        private bool repaintAll = true;
        private bool boundsChanged = true;

        internal void MarkElement(UIElement element)
        {
            if (element.WasPainting || element.PaintsContent)
            {
                AddDirty(element.PaintedArea);
            }

            boundsChanged = true;
        }

        internal void MarkSubtree(Visual visual)
        {
            if (visual is UIElement element)
            {
                MarkElement(element);
            }

            VisualCollection children = visual.VisualChildren;
            for (int i = 0; i < children.Count; i++)
            {
                MarkSubtree(children[i]);
            }
        }

        // Forgets what the elements had on screen, so that area is drawn again.
        internal void ReleaseSubtree(Visual visual)
        {
            if (visual is UIElement element)
            {
                if (element.WasPainting)
                {
                    AddDirty(element.PaintedArea);
                }

                element.WasPainting = false;
                element.PaintedArea = default;
                element.PaintedBounds = default;
            }

            VisualCollection children = visual.VisualChildren;
            for (int i = 0; i < children.Count; i++)
            {
                ReleaseSubtree(children[i]);
            }
        }

        /// <summary>
        /// Moves the areas that changed since the last call into <paramref name="target"/>.
        /// </summary>
        /// <returns><see langword="true"/> when the whole window has to be drawn again.</returns>
        internal bool TakeDirtyRegion(DirtyRegion target)
        {
            if (boundsChanged)
            {
                boundsChanged = false;
                ClipRectangle everything = new(int.MinValue, int.MinValue, int.MaxValue, int.MaxValue);
                TrackBounds(this, everything);
            }

            target.Clear();
            for (int i = 0; i < dirtyRegion.Count; i++)
            {
                target.Add(dirtyRegion[i]);
            }

            dirtyRegion.Clear();

            bool all = repaintAll;
            repaintAll = false;
            return all;
        }

        private void TrackBounds(Visual visual, ClipRectangle clip)
        {
            if (visual is not UIElement element)
            {
                return;
            }

            if (element.Visibility != Visibility.Visible)
            {
                ReleaseSubtree(element);
                return;
            }

            RectangleF bounds = element.PaintBounds;
            ClipRectangle area = DirtyRegion.Intersect(new ClipRectangle(bounds), clip);
            bool paints = element.PaintsContent;

            if (element.PaintedBounds != bounds || element.PaintedArea != area)
            {
                if (element.WasPainting)
                {
                    AddDirty(element.PaintedArea);
                }

                if (paints)
                {
                    AddDirty(area);
                }

                element.PaintedBounds = bounds;
                element.PaintedArea = area;
            }

            element.WasPainting = paints;

            ClipRectangle childClip = clip;
            if (element.ClipsContent)
            {
                childClip = area;
            }

            VisualCollection children = element.VisualChildren;
            for (int i = 0; i < children.Count; i++)
            {
                TrackBounds(children[i], childClip);
            }
        }

        // One extra unit for anti aliased edges.
        private void AddDirty(ClipRectangle area)
        {
            if (!DirtyRegion.IsEmpty(area))
            {
                dirtyRegion.Add(new ClipRectangle(area.Left - 1, area.Top - 1, area.Right + 1, area.Bottom + 1));
            }
        }
    }
}
