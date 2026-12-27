namespace HexaEngine.UI
{
    using Hexa.NET.Mathematics;
    using HexaEngine.UI.Graphics;

    public partial class UIElement
    {
        // What is currently on screen, a difference means the element moved, resized or got clipped.
        internal RectangleF PaintedBounds;
        internal ClipRectangle PaintedArea;
        internal bool WasPainting;

        /// <summary>
        /// Whether the element draws anything itself. Return <see langword="false"/> from elements that only hold children.
        /// </summary>
        protected internal virtual bool PaintsContent => true;

        /// <summary>
        /// The area the element draws into, in window coordinates. Override when drawing past the arranged size.
        /// </summary>
        protected internal virtual RectangleF PaintBounds => BoundingBox;

        /// <summary>
        /// Whether drawing is limited to <see cref="Visual.VisualClip"/>, including the children.
        /// </summary>
        protected internal virtual bool ClipsContent => false;

        private protected static bool IsVisibleBrush(Brush? brush)
        {
            if (brush == null)
            {
                return false;
            }

            if (brush is SolidColorBrush solid)
            {
                System.Numerics.Vector4 color = solid.Color;
                return color.W > 0;
            }

            return true;
        }
    }
}
