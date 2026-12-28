namespace HexaEngine.UI.Controls
{
    using HexaEngine.Core.Windows.Events;

    public class ScrollChangedEventArgs : RoutedEventArgs
    {
        public ScrollChangedEventArgs(float extentHeight, float extentHeightChange, float extentWidth, float extentWidthChange, float horizontalChange, float horizontalOffset, float verticalChange, float verticalOffset, float viewportHeight, float viewportHeightChange, float viewportWidth, float viewportWidthChange)
        {
            ExtentHeight = extentHeight;
            ExtentHeightChange = extentHeightChange;
            ExtentWidth = extentWidth;
            ExtentWidthChange = extentWidthChange;
            HorizontalChange = horizontalChange;
            HorizontalOffset = horizontalOffset;
            VerticalChange = verticalChange;
            VerticalOffset = verticalOffset;
            ViewportHeight = viewportHeight;
            ViewportHeightChange = viewportHeightChange;
            ViewportWidth = viewportWidth;
            ViewportWidthChange = viewportWidthChange;
        }

        public float ExtentHeight { get; internal set; }

        public float ExtentHeightChange { get; internal set; }

        public float ExtentWidth { get; internal set; }

        public float ExtentWidthChange { get; internal set; }

        public float HorizontalChange { get; internal set; }

        public float HorizontalOffset { get; internal set; }

        public float VerticalChange { get; internal set; }

        public float VerticalOffset { get; internal set; }

        public float ViewportHeight { get; internal set; }

        public float ViewportHeightChange { get; internal set; }

        public float ViewportWidth { get; internal set; }

        public float ViewportWidthChange { get; internal set; }
    }
}