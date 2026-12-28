namespace HexaEngine.UI.Controls
{
    using HexaEngine.Core.Input;
    using HexaEngine.Core.Input.Events;
    using HexaEngine.Core.Windows.Events;
    using HexaEngine.UI.Controls.Primitives;
    using HexaEngine.UI.Graphics;
    using System.Diagnostics.CodeAnalysis;
    using System.Numerics;

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public class ScrollViewer : ContentControl
    {
        public static readonly DependencyProperty<bool> CanContentScrollProperty = DependencyProperty.Register<ScrollViewer, bool>(nameof(CanContentScroll), false, new PropertyMetadata(false));

        public bool CanContentScroll { get => GetValue(CanContentScrollProperty); set => SetValue(CanContentScrollProperty, value); }

        public static readonly DependencyProperty<Visibility> ComputedHorizontalScrollBarVisibilityProperty = DependencyProperty.Register<ScrollViewer, Visibility>(nameof(ComputedHorizontalScrollBarVisibility), false, new PropertyMetadata(Visibility.Hidden));

        public Visibility ComputedHorizontalScrollBarVisibility { get => GetValue(ComputedHorizontalScrollBarVisibilityProperty); private set => SetValue(ComputedHorizontalScrollBarVisibilityProperty, value); }

        public static readonly DependencyProperty<Visibility> ComputedVerticalScrollBarVisibilityProperty = DependencyProperty.Register<ScrollViewer, Visibility>(nameof(ComputedVerticalScrollBarVisibility), false, new PropertyMetadata(Visibility.Hidden));

        public Visibility ComputedVerticalScrollBarVisibility { get => GetValue(ComputedVerticalScrollBarVisibilityProperty); private set => SetValue(ComputedVerticalScrollBarVisibilityProperty, value); }

        public static readonly DependencyProperty<float> ContentHorizontalOffsetProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(ContentHorizontalOffset), false, new PropertyMetadata(0f));

        public float ContentHorizontalOffset { get => GetValue(ContentHorizontalOffsetProperty); private set => SetValue(ContentHorizontalOffsetProperty, value); }

        public static readonly DependencyProperty<float> ContentVerticalOffsetProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(ContentVerticalOffset), false, new PropertyMetadata(0f));

        public float ContentVerticalOffset { get => GetValue(ContentVerticalOffsetProperty); private set => SetValue(ContentVerticalOffsetProperty, value); }

        public static readonly DependencyProperty<float> ExtentHeightProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(ExtentHeight), false, new PropertyMetadata(0f));

        public float ExtentHeight { get => GetValue(ExtentHeightProperty); private set => SetValue(ExtentHeightProperty, value); }

        public static readonly DependencyProperty<float> ExtentWidthProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(ExtentWidth), false, new PropertyMetadata(0f));

        public float ExtentWidth { get => GetValue(ExtentWidthProperty); private set => SetValue(ExtentWidthProperty, value); }

        public static readonly DependencyProperty<float> HorizontalOffsetProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(HorizontalOffset), false, new PropertyMetadata(0f));

        public float HorizontalOffset { get => GetValue(HorizontalOffsetProperty); private set => SetValue(HorizontalOffsetProperty, value); }

        public static readonly DependencyProperty<float> VerticalOffsetProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(VerticalOffset), false, new PropertyMetadata(0f));

        public float VerticalOffset { get => GetValue(VerticalOffsetProperty); private set => SetValue(VerticalOffsetProperty, value); }

        public static readonly DependencyProperty<ScrollBarVisibility> HorizontalScrollBarVisibilityProperty = DependencyProperty.Register<ScrollViewer, ScrollBarVisibility>(nameof(HorizontalScrollBarVisibility), false, new PropertyMetadata(ScrollBarVisibility.Disabled));

        public ScrollBarVisibility HorizontalScrollBarVisibility { get => GetValue(HorizontalScrollBarVisibilityProperty); set => SetValue(HorizontalScrollBarVisibilityProperty, value); }

        public static readonly DependencyProperty<ScrollBarVisibility> VerticalScrollBarVisibilityProperty = DependencyProperty.Register<ScrollViewer, ScrollBarVisibility>(nameof(VerticalScrollBarVisibility), false, new PropertyMetadata(ScrollBarVisibility.Hidden));

        public ScrollBarVisibility VerticalScrollBarVisibility { get => GetValue(VerticalScrollBarVisibilityProperty); set => SetValue(VerticalScrollBarVisibilityProperty, value); }

        public static readonly DependencyProperty<bool> IsDeferredScrollingEnabledProperty = DependencyProperty.Register<ScrollViewer, bool>(nameof(IsDeferredScrollingEnabled), false, new PropertyMetadata(false));

        public bool IsDeferredScrollingEnabled { get => GetValue(IsDeferredScrollingEnabledProperty); set => SetValue(IsDeferredScrollingEnabledProperty, value); }

        public static readonly DependencyProperty<bool> IsSmoothScrollingEnabledProperty = DependencyProperty.Register<ScrollViewer, bool>(nameof(IsSmoothScrollingEnabled), false, new PropertyMetadata(false));

        public bool IsSmoothScrollingEnabled { get => GetValue(IsSmoothScrollingEnabledProperty); set => SetValue(IsSmoothScrollingEnabledProperty, value); }

        public static readonly DependencyProperty<float> PanningDecelerationProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(PanningDeceleration), false, new PropertyMetadata(1f));

        public float PanningDeceleration { get => GetValue(PanningDecelerationProperty); set => SetValue(PanningDecelerationProperty, value); }

        public static readonly DependencyProperty<PanningMode> PanningModeProperty = DependencyProperty.Register<ScrollViewer, PanningMode>(nameof(PanningMode), false, new PropertyMetadata(PanningMode.None));

        public PanningMode PanningMode { get => GetValue(PanningModeProperty); set => SetValue(PanningModeProperty, value); }

        public static readonly DependencyProperty<float> PanningRatioProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(PanningRatio), false, new PropertyMetadata(1f));

        public float PanningRatio { get => GetValue(PanningRatioProperty); set => SetValue(PanningRatioProperty, value); }

        public static readonly DependencyProperty<float> ScrollableHeightProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(ScrollableHeight), false, new PropertyMetadata(0f));

        public float ScrollableHeight { get => GetValue(ScrollableHeightProperty); private set => SetValue(ScrollableHeightProperty, value); }

        public static readonly DependencyProperty<float> ScrollableWidthProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(ScrollableWidth), false, new PropertyMetadata(0f));

        public float ScrollableWidth { get => GetValue(ScrollableWidthProperty); private set => SetValue(ScrollableWidthProperty, value); }

        public static readonly DependencyProperty<float> ViewportHeightProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(ViewportHeight), false, new PropertyMetadata(0f));

        public float ViewportHeight { get => GetValue(ViewportHeightProperty); private set => SetValue(ViewportHeightProperty, value); }

        public static readonly DependencyProperty<float> ViewportWidthProperty = DependencyProperty.Register<ScrollViewer, float>(nameof(ViewportWidth), false, new PropertyMetadata(0f));

        public float ViewportWidth { get => GetValue(ViewportWidthProperty); private set => SetValue(ViewportWidthProperty, value); }

        public static readonly RoutedEvent<ScrollChangedEventArgs> ScrollChangedEvent = EventManager.Register<ScrollViewer, ScrollChangedEventArgs>(nameof(ScrollChanged), RoutingStrategy.Bubble);

        public event RoutedEventHandler<ScrollChangedEventArgs> ScrollChanged { add => AddHandler(ScrollChangedEvent, value); remove => RemoveHandler(ScrollChangedEvent, value); }

        private const float WheelStep = 40;
        private const float PanThreshold = 8;
        private readonly ScrollChangedEventArgs scrollChangedArgs = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        private readonly ScrollBar verticalScrollBar = new();
        private readonly ScrollBar horizontalScrollBar = new();
        private long? panFinger;
        private Vector2 panDistance;
        private bool isPanning;

        private bool CanPanHorizontally => PanningMode is PanningMode.HorizontalOnly or PanningMode.HorizontalFirst or PanningMode.VerticalFirst or PanningMode.Both && ScrollableWidth > 0;

        private bool CanPanVertically => PanningMode is PanningMode.VerticalOnly or PanningMode.HorizontalFirst or PanningMode.VerticalFirst or PanningMode.Both && ScrollableHeight > 0;

        private bool CanPan => CanPanHorizontally || CanPanVertically;

        private bool HasCorner => verticalScrollBar.ActualWidth > 0 && horizontalScrollBar.ActualHeight > 0;

        public ScrollViewer()
        {
            horizontalScrollBar.Orientation = Orientation.Horizontal;
        }

        private static bool IsScrollBarShown(ScrollBarVisibility visibility, float extent, float viewport)
        {
            return visibility switch
            {
                ScrollBarVisibility.Visible => true,
                ScrollBarVisibility.Auto => extent > viewport,
                _ => false,
            };
        }

        // The area inside the border, which holds the content and the scroll bar.
        private static Vector2 InnerSize(Vector2 size, Thickness border)
        {
            return Vector2.Max(size - border.Size, Vector2.Zero);
        }

        public override void Initialize()
        {
            base.Initialize();

            // Added after the content, so the bars are the topmost children for hit testing.
            if (verticalScrollBar.VisualParent == null)
            {
                AddVisualChild(verticalScrollBar);
                AddVisualChild(horizontalScrollBar);
            }

            verticalScrollBar.Initialize();
            horizontalScrollBar.Initialize();
        }

        internal override void Uninitialize()
        {
            verticalScrollBar.Uninitialize();
            horizontalScrollBar.Uninitialize();
            base.Uninitialize();
        }

        protected override Vector2 MeasureOverride(Vector2 availableSize)
        {
            var verticalVisibility = VerticalScrollBarVisibility;
            var horizontalVisibility = HorizontalScrollBarVisibility;
            bool vertical = verticalVisibility != ScrollBarVisibility.Disabled;
            bool horizontal = horizontalVisibility != ScrollBarVisibility.Disabled;

            if (Content is not UIElement element || !vertical && !horizontal)
            {
                return base.MeasureOverride(availableSize);
            }

            var borderSize = BorderThickness.Size;
            var innerSize = availableSize - borderSize;

            Vector2 reserved = default;
            if (verticalVisibility is ScrollBarVisibility.Visible or ScrollBarVisibility.Auto)
            {
                reserved.X = ScrollBar.DefaultThickness;
            }

            if (horizontalVisibility == ScrollBarVisibility.Visible)
            {
                reserved.Y = ScrollBar.DefaultThickness;
            }

            var desired = MeasureContent(element, innerSize - reserved, vertical, horizontal);

            // An automatic horizontal bar only takes up height when the content is too wide.
            if (horizontalVisibility == ScrollBarVisibility.Auto && desired.X > innerSize.X - reserved.X)
            {
                reserved.Y = ScrollBar.DefaultThickness;
                desired = MeasureContent(element, innerSize - reserved, vertical, horizontal);
            }

            return Vector2.Min(desired + reserved + borderSize, availableSize);
        }

        private static Vector2 MeasureContent(UIElement element, Vector2 viewport, bool vertical, bool horizontal)
        {
            var size = viewport;
            if (vertical && element.VerticalAlignment != VerticalAlignment.Stretch)
            {
                size.Y = float.MaxValue;
            }

            if (horizontal && element.HorizontalAlignment != HorizontalAlignment.Stretch)
            {
                size.X = float.MaxValue;
            }

            element.Measure(size);
            return element.DesiredSize;
        }

        protected override Vector2 ArrangeOverwrite(Vector2 size)
        {
            Thickness border = BorderThickness;
            Vector2 inner = InnerSize(size, border);

            if (Content is not UIElement element)
            {
                ArrangeScrollBars(border, inner, false, false);
                return base.ArrangeOverwrite(size);
            }

            var verticalVisibility = VerticalScrollBarVisibility;
            var horizontalVisibility = HorizontalScrollBarVisibility;
            var desired = element.DesiredSize;

            // Each bar narrows the viewport of the other axis.
            bool showVertical = IsScrollBarShown(verticalVisibility, desired.Y, inner.Y);
            var viewportWidth = inner.X;
            if (showVertical)
            {
                viewportWidth -= ScrollBar.DefaultThickness;
            }

            bool showHorizontal = IsScrollBarShown(horizontalVisibility, desired.X, viewportWidth);
            var viewportHeight = inner.Y;
            if (showHorizontal)
            {
                viewportHeight -= ScrollBar.DefaultThickness;
            }

            if (showHorizontal && !showVertical && IsScrollBarShown(verticalVisibility, desired.Y, viewportHeight))
            {
                showVertical = true;
                viewportWidth -= ScrollBar.DefaultThickness;
            }

            Vector2 viewport = Vector2.Max(new(viewportWidth, viewportHeight), Vector2.Zero);
            Vector2 extent = viewport;
            if (verticalVisibility != ScrollBarVisibility.Disabled)
            {
                extent.Y = desired.Y;
            }

            if (horizontalVisibility != ScrollBarVisibility.Disabled)
            {
                extent.X = desired.X;
            }

            Vector2 scrollable = Vector2.Max(extent - viewport, Vector2.Zero);
            Vector2 offset = Vector2.Clamp(new(HorizontalOffset, VerticalOffset), Vector2.Zero, scrollable);

            Vector2 oldExtent = new(ExtentWidth, ExtentHeight);
            Vector2 oldViewport = new(ViewportWidth, ViewportHeight);
            Vector2 oldOffset = new(HorizontalOffset, VerticalOffset);

            ViewportWidth = viewport.X;
            ViewportHeight = viewport.Y;
            ExtentWidth = extent.X;
            ExtentHeight = extent.Y;
            ScrollableWidth = scrollable.X;
            ScrollableHeight = scrollable.Y;
            HorizontalOffset = offset.X;
            VerticalOffset = offset.Y;

            verticalScrollBar.Maximum = scrollable.Y;
            verticalScrollBar.ViewportSize = viewport.Y;
            verticalScrollBar.SmallChange = WheelStep;
            verticalScrollBar.LargeChange = viewport.Y;
            verticalScrollBar.Value = offset.Y;
            horizontalScrollBar.Maximum = scrollable.X;
            horizontalScrollBar.ViewportSize = viewport.X;
            horizontalScrollBar.SmallChange = WheelStep;
            horizontalScrollBar.LargeChange = viewport.X;
            horizontalScrollBar.Value = offset.X;

            ArrangeScrollBars(border, inner, showVertical, showHorizontal);

            Vector2 origin = BaseOffset.Translation + new Vector2(border.Left, border.Top) - offset;
            element.Arrange(new(origin, Vector2.Max(extent, viewport)));

            RaiseScrollChanged(oldExtent, oldViewport, oldOffset);

            return size;
        }

        private void ArrangeScrollBars(Thickness border, Vector2 inner, bool showVertical, bool showHorizontal)
        {
            Vector2 corner = default;
            if (showVertical && showHorizontal)
            {
                corner = new(ScrollBar.DefaultThickness);
            }

            Vector2 verticalSize = default;
            if (showVertical)
            {
                verticalSize = new(ScrollBar.DefaultThickness, inner.Y - corner.Y);
            }

            Vector2 horizontalSize = default;
            if (showHorizontal)
            {
                horizontalSize = new(inner.X - corner.X, ScrollBar.DefaultThickness);
            }

            Vector2 origin = BaseOffset.Translation + new Vector2(border.Left, border.Top);
            ArrangeScrollBar(verticalScrollBar, origin + new Vector2(inner.X - verticalSize.X, 0), verticalSize);
            ArrangeScrollBar(horizontalScrollBar, origin + new Vector2(0, inner.Y - horizontalSize.Y), horizontalSize);
        }

        private static void ArrangeScrollBar(ScrollBar bar, Vector2 origin, Vector2 size)
        {
            bar.Measure(size);
            bar.Arrange(new(origin, size));
        }

        protected override void OnMouseWheel(MouseWheelEventArgs args)
        {
            var x = args.Wheel.X;
            var y = args.Wheel.Y;

            // Shift turns the wheel sideways, as does content that only scrolls that way.
            if (ScrollableHeight == 0 || Keyboard.IsDown(Key.LShift) || Keyboard.IsDown(Key.RShift))
            {
                x -= y;
                y = 0;
            }

            ScrollTo(HorizontalOffset + x * WheelStep, VerticalOffset - y * WheelStep);
        }

        protected override void OnTouchMove(TouchMoveEventArgs args)
        {
            base.OnTouchMove(args);

            if (!CanPan)
            {
                return;
            }

            var delta = GetTouchPosition(args.Dx, args.Dy);
            bool sideways = MathF.Abs(delta.X) > MathF.Abs(delta.Y);
            if (!IsDragOwnedByChild(args.Source, args.FingerId, sideways))
            {
                Pan(args.FingerId, delta);
            }
        }

        private bool IsDragOwnedByChild(object? source, long fingerId, bool sideways)
        {
            var current = source as DependencyObject;
            while (current != null && current != this)
            {
                if (current is Thumb || current is TextBoxBase)
                {
                    return true;
                }

                if (current is ScrollBar bar && bar.IsDraggedBy(fingerId))
                {
                    return true;
                }

                if (current is ScrollViewer viewer && viewer.OwnsDrag(fingerId, sideways))
                {
                    return true;
                }

                current = current.Parent;
            }

            return false;
        }

        private bool OwnsDrag(long fingerId, bool sideways)
        {
            if (panFinger == fingerId && isPanning)
            {
                return true;
            }

            return sideways ? CanPanHorizontally : CanPanVertically;
        }

        private void Pan(long fingerId, Vector2 delta)
        {
            if (panFinger != fingerId)
            {
                panFinger = fingerId;
                panDistance = default;
                isPanning = false;
            }

            if (!CanPanHorizontally)
            {
                delta.X = 0;
            }

            if (!CanPanVertically)
            {
                delta.Y = 0;
            }

            if (!isPanning)
            {
                panDistance += delta;
                if (panDistance.Length() < PanThreshold)
                {
                    return;
                }

                isPanning = true;
                delta = panDistance;
                CaptureTouch(fingerId);
            }

            Vector2 scroll = delta * PanningRatio;
            ScrollTo(HorizontalOffset - scroll.X, VerticalOffset - scroll.Y);
        }

        private void CaptureTouch(long fingerId)
        {
            var current = Parent;
            while (current != null)
            {
                if (current is Window window)
                {
                    window.CaptureTouch(fingerId, this);
                    return;
                }

                current = current.Parent;
            }
        }

        protected override void OnTouchUp(TouchEventArgs args)
        {
            base.OnTouchUp(args);

            if (panFinger == args.FingerId)
            {
                panFinger = null;
            }
        }

        private void ScrollTo(float horizontal, float vertical)
        {
            horizontal = Math.Clamp(horizontal, 0, ScrollableWidth);
            vertical = Math.Clamp(vertical, 0, ScrollableHeight);
            if (horizontal != HorizontalOffset || vertical != VerticalOffset)
            {
                Vector2 oldOffset = new(HorizontalOffset, VerticalOffset);
                HorizontalOffset = horizontal;
                VerticalOffset = vertical;
                InvalidateArrange();
                RaiseScrollChanged(new(ExtentWidth, ExtentHeight), new(ViewportWidth, ViewportHeight), oldOffset);
            }
        }

        private void RaiseScrollChanged(Vector2 oldExtent, Vector2 oldViewport, Vector2 oldOffset)
        {
            Vector2 extent = new(ExtentWidth, ExtentHeight);
            Vector2 viewport = new(ViewportWidth, ViewportHeight);
            Vector2 offset = new(HorizontalOffset, VerticalOffset);
            if (extent == oldExtent && viewport == oldViewport && offset == oldOffset)
            {
                return;
            }

            var args = scrollChangedArgs;
            args.ExtentWidth = extent.X;
            args.ExtentHeight = extent.Y;
            args.ExtentWidthChange = extent.X - oldExtent.X;
            args.ExtentHeightChange = extent.Y - oldExtent.Y;
            args.ViewportWidth = viewport.X;
            args.ViewportHeight = viewport.Y;
            args.ViewportWidthChange = viewport.X - oldViewport.X;
            args.ViewportHeightChange = viewport.Y - oldViewport.Y;
            args.HorizontalOffset = offset.X;
            args.VerticalOffset = offset.Y;
            args.HorizontalChange = offset.X - oldOffset.X;
            args.VerticalChange = offset.Y - oldOffset.Y;
            args.RoutedEvent = ScrollChangedEvent;
            args.Handled = false;
            RaiseEvent(args);
        }

        internal void OnScrollBarValueChanged(ScrollBar bar)
        {
            if (bar == verticalScrollBar)
            {
                ScrollTo(HorizontalOffset, bar.Value);
            }
            else if (bar == horizontalScrollBar)
            {
                ScrollTo(bar.Value, VerticalOffset);
            }
        }

        protected internal override bool PaintsContent => HasCorner || base.PaintsContent;

        protected override void OnRender(UICommandList commandList)
        {
            Thickness border = BorderThickness;
            Vector2 inner = InnerSize(new(ActualWidth, ActualHeight), border);

            // Scrolled content must not paint over the border.
            Vector2 origin = BaseOffset.Translation + new Vector2(border.Left, border.Top);
            commandList.PushClipRect(new ClipRectangle(origin, inner));
            base.OnRender(commandList);
            commandList.PopClipRect();

            verticalScrollBar.Render(commandList);
            horizontalScrollBar.Render(commandList);

            if (HasCorner)
            {
                commandList.FillRect(inner - new Vector2(ScrollBar.DefaultThickness), inner, Brushes.LightGray);
            }
        }
    }
}
