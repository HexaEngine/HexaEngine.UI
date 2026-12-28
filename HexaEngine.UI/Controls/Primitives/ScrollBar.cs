namespace HexaEngine.UI.Controls.Primitives
{
    using HexaEngine.Core.Input;
    using HexaEngine.Core.Input.Events;
    using HexaEngine.UI.Graphics;
    using System.Diagnostics.CodeAnalysis;
    using System.Numerics;

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public class ScrollBar : RangeBase
    {
        internal const float DefaultThickness = 12;
        private const float MinThumbLength = 20;
        private const float ArrowSize = 3;
        private long? thumbFinger;

        public static readonly DependencyProperty<float> ViewportSizeProperty = DependencyProperty.Register<ScrollBar, float>(nameof(ViewportSize), false, new FrameworkMetadata(0f) { AffectsRender = true });

        public float ViewportSize { get => GetValue(ViewportSizeProperty); set => SetValue(ViewportSizeProperty, value); }

        public static readonly DependencyProperty<Orientation> OrientationProperty = DependencyProperty.Register<ScrollBar, Orientation>(nameof(Orientation), false, new FrameworkMetadata(Orientation.Vertical) { AffectsMeasure = true, AffectsArrange = true, AffectsRender = true });

        public Orientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }

        private bool IsHorizontal => Orientation == Orientation.Horizontal;

        private float Length => IsHorizontal ? ActualWidth : ActualHeight;

        private float ButtonLength => Length >= DefaultThickness * 3 ? DefaultThickness : 0;

        private float TrackLength => Length - ButtonLength * 2;

        public ScrollBar()
        {
            Focusable = false;
        }

        internal bool IsDraggedBy(long fingerId)
        {
            return thumbFinger == fingerId;
        }

        protected override Vector2 MeasureOverride(Vector2 availableSize)
        {
            var length = availableSize.Y;
            var thickness = availableSize.X;
            if (IsHorizontal)
            {
                (length, thickness) = (thickness, length);
            }

            if (length == float.MaxValue)
            {
                length = MinThumbLength;
            }

            thickness = MathF.Min(DefaultThickness, thickness);
            if (IsHorizontal)
            {
                return new(length, thickness);
            }

            return new(thickness, length);
        }

        private void GetThumb(out float thumbStart, out float thumbLength)
        {
            var trackLength = TrackLength;
            var range = Maximum - Minimum;

            thumbLength = trackLength;
            thumbStart = ButtonLength;
            if (range > 0)
            {
                var proportional = trackLength * ViewportSize / (range + ViewportSize);
                thumbLength = MathF.Min(MathF.Max(proportional, MinThumbLength), trackLength);
                thumbStart += (trackLength - thumbLength) * (Value - Minimum) / range;
            }
        }

        private bool Contains(Vector2 point)
        {
            var position = point - BaseOffset.Translation;
            return position.X >= 0 && position.X <= ActualWidth && position.Y >= 0 && position.Y <= ActualHeight;
        }

        private bool Press(Vector2 point)
        {
            var position = point - BaseOffset.Translation;
            var along = IsHorizontal ? position.X : position.Y;

            if (along < ButtonLength)
            {
                ChangeValue(-SmallChange);
                return false;
            }

            if (along > Length - ButtonLength)
            {
                ChangeValue(SmallChange);
                return false;
            }

            GetThumb(out var thumbStart, out var thumbLength);
            if (along < thumbStart)
            {
                ChangeValue(-LargeChange);
            }
            else if (along > thumbStart + thumbLength)
            {
                ChangeValue(LargeChange);
            }

            return true;
        }

        private void ChangeValue(float change)
        {
            Value = MathF.Max(Minimum, MathF.Min(Value + change, Maximum));
        }

        private void DragThumb(Vector2 delta)
        {
            GetThumb(out _, out var thumbLength);
            var travel = TrackLength - thumbLength;
            if (travel > 0)
            {
                var distance = IsHorizontal ? delta.X : delta.Y;
                ChangeValue(distance * (Maximum - Minimum) / travel);
            }
        }

        protected override void OnValueChanged()
        {
            if (Parent is ScrollViewer viewer)
            {
                viewer.OnScrollBarValueChanged(this);
            }
        }

        protected override void OnMouseDown(MouseButtonEventArgs args)
        {
            base.OnMouseDown(args);

            if (args.Button == MouseButton.Left && Contains(args.Position) && Press(args.Position))
            {
                CaptureMouse();
            }
        }

        protected override void OnMouseMove(MouseMoveEventArgs args)
        {
            base.OnMouseMove(args);

            if (IsMouseCaptured)
            {
                DragThumb(new(args.RelX, args.RelY));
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

        protected override void OnTouchDown(TouchEventArgs args)
        {
            base.OnTouchDown(args);

            var position = GetTouchPosition(args.X, args.Y);
            if (Contains(position) && Press(position))
            {
                thumbFinger = args.FingerId;
            }
        }

        protected override void OnTouchMove(TouchMoveEventArgs args)
        {
            base.OnTouchMove(args);

            if (IsDraggedBy(args.FingerId))
            {
                var delta = GetTouchPosition(args.Dx, args.Dy);
                DragThumb(delta);
            }
        }

        protected override void OnTouchUp(TouchEventArgs args)
        {
            base.OnTouchUp(args);

            if (IsDraggedBy(args.FingerId))
            {
                thumbFinger = null;
            }
        }

        protected internal override bool PaintsContent => ActualWidth > 0 && ActualHeight > 0;

        protected override void OnRender(UICommandList commandList)
        {
            GetThumb(out var thumbStart, out var thumbLength);

            Vector2 size = new(ActualWidth, ActualHeight);
            Vector2 thumbMin = new(0, thumbStart);
            Vector2 thumbMax = new(size.X, thumbStart + thumbLength);
            if (IsHorizontal)
            {
                thumbMin = new(thumbStart, 0);
                thumbMax = new(thumbStart + thumbLength, size.Y);
            }

            commandList.FillRect(Vector2.Zero, size, Brushes.LightGray);
            commandList.FillRect(thumbMin, thumbMax, Brushes.DarkGray);

            var button = ButtonLength;
            if (button > 0)
            {
                var axis = Vector2.UnitY;
                if (IsHorizontal)
                {
                    axis = Vector2.UnitX;
                }

                Vector2 half = new(button * 0.5f);
                DrawArrow(commandList, half, -axis);
                DrawArrow(commandList, size - half, axis);
            }
        }

        private static unsafe void DrawArrow(UICommandList commandList, Vector2 center, Vector2 direction)
        {
            Vector2 side = new(-direction.Y, direction.X);
            Vector2* points = stackalloc Vector2[3];
            points[0] = center + direction * ArrowSize;
            points[1] = center - direction * ArrowSize + side * ArrowSize;
            points[2] = center - direction * ArrowSize - side * ArrowSize;
            commandList.FillConvexPath(points, 3, Brushes.Black, uint.MaxValue);
        }
    }
}
