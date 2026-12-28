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

        public static readonly DependencyProperty<ScrollBarVisibility> HorizontalScrollBarVisibilityProperty = DependencyProperty.Register<ScrollViewer, ScrollBarVisibility>(nameof(HorizontalScrollBarVisibility), false, new PropertyMetadata(ScrollBarVisibility.Hidden));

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

        private const float ScrollBarWidth = 12;
        private const float MinThumbHeight = 20;
        private const float WheelStep = 40;
        private const float PanThreshold = 8;
        private long? thumbFinger;
        private long? panFinger;
        private float panDistance;
        private bool isPanning;

        private bool CanPan => PanningMode is PanningMode.VerticalOnly or PanningMode.VerticalFirst or PanningMode.Both && ScrollableHeight > 0;

        private bool IsScrollBarShown => VerticalScrollBarVisibility switch
        {
            ScrollBarVisibility.Visible => true,
            ScrollBarVisibility.Auto => ScrollableHeight > 0,
            _ => false,
        };

        // The area inside the border, which holds the content and the scroll bar.
        private static Vector2 InnerSize(Vector2 size, Thickness border)
        {
            return Vector2.Max(size - border.Size, Vector2.Zero);
        }

        protected override Vector2 MeasureOverride(Vector2 availableSize)
        {
            if (Content is not UIElement element || VerticalScrollBarVisibility == ScrollBarVisibility.Disabled)
            {
                return base.MeasureOverride(availableSize);
            }

            var borderSize = BorderThickness.Size;
            var innerSize = availableSize - borderSize;
            if (VerticalScrollBarVisibility is ScrollBarVisibility.Visible or ScrollBarVisibility.Auto)
            {
                innerSize.X -= ScrollBarWidth;
            }

            float height = element.VerticalAlignment == VerticalAlignment.Stretch ? innerSize.Y : float.MaxValue;
            element.Measure(new(innerSize.X, height));

            var desired = element.DesiredSize;
            if (VerticalScrollBarVisibility is ScrollBarVisibility.Visible or ScrollBarVisibility.Auto)
            {
                desired.X += ScrollBarWidth;
            }

            return Vector2.Min(desired + borderSize, availableSize);
        }

        protected override Vector2 ArrangeOverwrite(Vector2 size)
        {
            if (Content is not UIElement element)
            {
                return base.ArrangeOverwrite(size);
            }

            Thickness border = BorderThickness;
            Vector2 inner = InnerSize(size, border);

            var viewport = inner.Y;
            float extent = VerticalScrollBarVisibility == ScrollBarVisibility.Disabled ? viewport : element.DesiredSize.Y;
            var scrollable = MathF.Max(extent - viewport, 0);
            var offset = Math.Clamp(VerticalOffset, 0, scrollable);

            if (ViewportHeight != viewport)
            {
                ViewportHeight = viewport;
            }

            if (ExtentHeight != extent)
            {
                ExtentHeight = extent;
            }

            if (ScrollableHeight != scrollable)
            {
                ScrollableHeight = scrollable;
            }

            if (VerticalOffset != offset)
            {
                VerticalOffset = offset;
            }


            var width = inner.X;
            if (IsScrollBarShown)
            {
                width = MathF.Max(width - ScrollBarWidth, 0);
            }

            Vector2 origin = BaseOffset.Translation + new Vector2(border.Left, border.Top - offset);
            element.Arrange(new(origin, new Vector2(width, MathF.Max(extent, viewport))));

            return size;
        }

        protected override void OnMouseWheel(MouseWheelEventArgs args)
        {
            ScrollTo(VerticalOffset - args.Wheel.Y * WheelStep);
        }

        protected override void OnMouseDown(MouseButtonEventArgs args)
        {
            base.OnMouseDown(args);

            if (args.Button == MouseButton.Left && IsOverThumb(args.Position))
            {
                CaptureMouse();
            }
        }

        private bool IsOverThumb(Vector2 point)
        {
            if (!IsScrollBarShown)
            {
                return false;
            }

            Thickness border = BorderThickness;
            var position = point - BaseOffset.Translation - new Vector2(border.Left, border.Top);
            float right = InnerSize(new(ActualWidth, ActualHeight), border).X;
            GetThumb(out var thumbY, out var thumbHeight);
            return position.X >= right - ScrollBarWidth && position.X <= right && position.Y >= thumbY && position.Y <= thumbY + thumbHeight;
        }

        private void DragThumb(float delta)
        {
            GetThumb(out _, out var thumbHeight);
            var travel = InnerSize(new(ActualWidth, ActualHeight), BorderThickness).Y - thumbHeight;
            if (travel > 0)
            {
                ScrollTo(VerticalOffset + delta * ScrollableHeight / travel);
            }
        }

        protected override void OnTouchDown(TouchEventArgs args)
        {
            base.OnTouchDown(args);

            var position = GetTouchPosition(args.X, args.Y);
            if (IsOverThumb(position))
            {
                thumbFinger = args.FingerId;
            }
        }

        protected override void OnTouchMove(TouchMoveEventArgs args)
        {
            base.OnTouchMove(args);

            var delta = GetTouchPosition(args.Dx, args.Dy);
            if (thumbFinger == args.FingerId)
            {
                DragThumb(delta.Y);
                return;
            }

            if (CanPan && !IsDragOwnedByChild(args.Source))
            {
                Pan(args.FingerId, delta.Y);
            }
        }

        private bool IsDragOwnedByChild(object? source)
        {
            var current = source as DependencyObject;
            while (current != null && current != this)
            {
                if (current is Thumb || current is TextBoxBase)
                {
                    return true;
                }

                if (current is ScrollViewer viewer && viewer.CanPan)
                {
                    return true;
                }

                current = current.Parent;
            }

            return false;
        }

        private void Pan(long fingerId, float delta)
        {
            if (panFinger != fingerId)
            {
                panFinger = fingerId;
                panDistance = 0;
                isPanning = false;
            }

            if (!isPanning)
            {
                panDistance += delta;
                if (MathF.Abs(panDistance) < PanThreshold)
                {
                    return;
                }

                isPanning = true;
                delta = panDistance;
                CaptureTouch(fingerId);
            }

            ScrollTo(VerticalOffset - delta * PanningRatio);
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

            if (thumbFinger == args.FingerId)
            {
                thumbFinger = null;
            }

            if (panFinger == args.FingerId)
            {
                panFinger = null;
            }
        }

        protected override void OnMouseMove(MouseMoveEventArgs args)
        {
            base.OnMouseMove(args);

            if (IsMouseCaptured)
            {
                DragThumb(args.RelY);
            }
        }

        protected override void OnMouseUp(MouseButtonEventArgs args)
        {
            base.OnMouseUp(args);

            if (args.Button == MouseButton.Left)
            {
                ReleaseMouseCapture();
            }
        }

        private void ScrollTo(float value)
        {
            var offset = Math.Clamp(value, 0, ScrollableHeight);
            if (offset != VerticalOffset)
            {
                VerticalOffset = offset;
                InvalidateArrange();
            }
        }

        private void GetThumb(out float thumbY, out float thumbHeight)
        {
            var trackHeight = InnerSize(new(ActualWidth, ActualHeight), BorderThickness).Y;
            var scrollable = ScrollableHeight;

            thumbHeight = trackHeight;
            thumbY = 0;
            if (scrollable > 0)
            {
                var proportional = trackHeight * ViewportHeight / ExtentHeight;
                thumbHeight = MathF.Min(MathF.Max(proportional, MinThumbHeight), trackHeight);
                thumbY = (trackHeight - thumbHeight) * VerticalOffset / scrollable;
            }
        }

        protected internal override bool PaintsContent => IsScrollBarShown || base.PaintsContent;

        protected override void OnRender(UICommandList commandList)
        {
            Thickness border = BorderThickness;
            Vector2 inner = InnerSize(new(ActualWidth, ActualHeight), border);

            // Scrolled content must not paint over the border.
            Vector2 origin = BaseOffset.Translation + new Vector2(border.Left, border.Top);
            commandList.PushClipRect(new ClipRectangle(origin, inner));
            base.OnRender(commandList);
            commandList.PopClipRect();

            if (!IsScrollBarShown)
            {
                return;
            }

            GetThumb(out var thumbY, out var thumbHeight);
            var trackHeight = inner.Y;
            float x = inner.X - ScrollBarWidth;

            commandList.FillRect(new Vector2(x, 0), new Vector2(x + ScrollBarWidth, trackHeight), Brushes.LightGray);
            commandList.FillRect(new Vector2(x, thumbY), new Vector2(x + ScrollBarWidth, thumbY + thumbHeight), Brushes.DarkGray);
        }
    }
}