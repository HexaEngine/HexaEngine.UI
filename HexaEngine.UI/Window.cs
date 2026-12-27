namespace HexaEngine.UI
{
    using Hexa.NET.Mathematics;
    using HexaEngine.Core;
    using HexaEngine.Core.Input;
    using HexaEngine.Core.Input.Events;
    using HexaEngine.Core.Windows.Events;
    using HexaEngine.UI.Animation;
    using HexaEngine.UI.Controls;
    using System.Numerics;

    public partial class Window : ContentControl, IChildContainer, IDisposable
    {
        private UIElement? mouseFocused;
        private bool disposedValue;
        private bool shown;
        private bool hovered;
        private Matrix3x2 inputTransform = Matrix3x2.Identity;

        private const uint TouchMouseId = uint.MaxValue;
        private readonly Dictionary<long, UIElement> touchTargets = [];

        public static readonly DependencyProperty<Color> BackgroundColorProperty = DependencyProperty.Register<Window, Color>(nameof(BackgroundColor), false, new FrameworkMetadata(Colors.White) { AffectsRender = true });

        public Color BackgroundColor { get => GetValue(BackgroundColorProperty); set => SetValue(BackgroundColorProperty, value); }

        public static readonly DependencyProperty<string?> TitleProperty = DependencyProperty.Register<Window, string?>(nameof(Title), false, new FrameworkMetadata() { AffectsRender = true });

        public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }

        public UIElementCollection Children { get; } = null!;

        public float X { get; set; }

        public float Y { get; set; }

        public bool Hovered { get => hovered; }

        public event EventHandler? OnInvalidateVisual;

        public Window()
        {
        }

        public Window(string title, float width, float height)
        {
            Title = title;
            Children = new(this);

            Width = width;
            Height = height;
        }

        public void Show()
        {
            Initialize();
            shown = true;
        }

        public new void Initialize()
        {
            Mouse.Moved += MouseMoved;
            Mouse.ButtonDown += MouseButtonDown;
            Mouse.ButtonUp += MouseButtonUp;
            Mouse.Wheel += MouseWheel;

            TouchDevices.TouchDown += TouchPressed;
            TouchDevices.TouchUp += TouchReleased;
            TouchDevices.TouchMotion += TouchMoved;

            Keyboard.KeyDown += KeyboardKeyDown;
            Keyboard.KeyUp += KeyboardKeyUp;
            Keyboard.TextInput += KeyboardTextInput;

            base.Initialize();
            InvalidateArrange();
        }

        private new void MouseWheel(object? sender, MouseWheelEventArgs e)
        {
            e.RoutedEvent = MouseWheelEvent;
            GetEnabledTarget(mouseFocused)?.RaiseEvent(e);
        }

        private static UIElement? GetEnabledTarget(UIElement? element)
        {
            var target = element;
            for (DependencyObject? current = element; current != null; current = current.Parent)
            {
                if (current is UIElement parent && !parent.IsEnabled)
                {
                    target = current.Parent as UIElement;
                }
            }

            return target;
        }

        private UIElement? GetMouseTarget()
        {
            var captured = Captured as UIElement;
            return GetEnabledTarget(captured ?? mouseFocused);
        }

        private static IInputElement? GetKeyboardTarget()
        {
            var focused = Focused;
            return focused is UIElement element && GetEnabledTarget(element) != element ? null : focused;
        }

        private void KeyboardTextInput(object? sender, TextInputEventArgs e)
        {
            e.RoutedEvent = TextInputEvent;
            GetKeyboardTarget()?.RaiseEvent(e);
        }

        private void KeyboardKeyUp(object? sender, KeyboardEventArgs e)
        {
            e.RoutedEvent = KeyUpEvent;
            GetKeyboardTarget()?.RaiseEvent(e);
        }

        private void KeyboardKeyDown(object? sender, KeyboardEventArgs e)
        {
            e.RoutedEvent = KeyDownEvent;
            GetKeyboardTarget()?.RaiseEvent(e);
        }

        private void MouseButtonUp(object? sender, MouseButtonEventArgs e)
        {
            if (e.MouseId != TouchMouseId)
            {
                RaiseMouseButton(e, MouseUpEvent);
            }
        }

        private void MouseButtonDown(object? sender, MouseButtonEventArgs e)
        {
            if (e.MouseId != TouchMouseId)
            {
                RaiseMouseButton(e, MouseDownEvent);
            }
        }

        private void RaiseMouseButton(MouseButtonEventArgs e, RoutedEvent<MouseButtonEventArgs> routedEvent)
        {
            var position = e.Position;
            e.Position = Vector2.Transform(Mouse.Global, inputTransform);
            e.RoutedEvent = routedEvent;
            GetMouseTarget()?.RaiseEvent(e);
            e.Position = position;
        }

        internal void CaptureTouch(long fingerId, UIElement element)
        {
            if (touchTargets.ContainsKey(fingerId))
            {
                touchTargets[fingerId] = element;
            }
        }

        private void TouchPressed(object? sender, TouchEventArgs e)
        {
            var hit = VisualTreeHelper.HitTest(this, GetTouchPosition(e.X, e.Y));
            var target = GetEnabledTarget(hit.VisualHit?.FindFirstObject<UIElement>());
            if (target == null)
            {
                return;
            }

            touchTargets[e.FingerId] = target;
            e.RoutedEvent = TouchDownEvent;
            e.Handled = false;
            target.RaiseEvent(e);
        }

        private void TouchMoved(object? sender, TouchMoveEventArgs e)
        {
            if (touchTargets.TryGetValue(e.FingerId, out var target))
            {
                e.RoutedEvent = TouchMoveEvent;
                e.Handled = false;
                target.RaiseEvent(e);
            }
        }

        private void TouchReleased(object? sender, TouchEventArgs e)
        {
            if (touchTargets.Remove(e.FingerId, out var target))
            {
                e.RoutedEvent = TouchUpEvent;
                e.Handled = false;
                target.RaiseEvent(e);
            }
        }

        private void MouseMoved(object? sender, MouseMoveEventArgs e)
        {
            if (e.MouseId == TouchMouseId)
            {
                return;
            }

            var x = e.X;
            var y = e.Y;
            var relX = e.RelX;
            var relY = e.RelY;
            var position = new Vector2(x, y);
            Vector2 adjusted = Vector2.Transform(position, inputTransform);

            if (Captured is UIElement captured)
            {
                e.X = adjusted.X;
                e.Y = adjusted.Y;
                e.RelX = relX * inputTransform.M11;
                e.RelY = relY * inputTransform.M22;
                e.RoutedEvent = MouseMoveEvent;
                GetEnabledTarget(captured)?.RaiseEvent(e);
                e.X = x;
                e.Y = y;
                e.RelX = relX;
                e.RelY = relY;
                return;
            }

            if (adjusted.X < X || adjusted.Y < Y || adjusted.X > X + Width || adjusted.Y > Y + Height)
            {
                if (hovered)
                {
                    hovered = false;
                    OnMouseLeave();
                }
                return;
            }

            if (!hovered)
            {
                hovered = true;
                OnMouseEnter();
            }

            var result = VisualTreeHelper.HitTest(this, adjusted);
            if (result.VisualHit == null)
            {
                return;
            }

            e.X = adjusted.X;
            e.Y = adjusted.Y;
            e.RelX = relX * inputTransform.M11;
            e.RelY = relY * inputTransform.M22;

            var first = GetEnabledTarget(result.VisualHit.FindFirstObject<UIElement>());

            if (first != null)
            {
                UpdateMouseFocus(first);

                e.RoutedEvent = MouseMoveEvent;
                first.RaiseEvent(e);
            }

            e.X = x;
            e.Y = y;
            e.RelX = relX;
            e.RelY = relY;
        }

        protected virtual void OnMouseLeave()
        {
            mouseLeaveEventArgs.Handled = false;
            mouseFocused?.RaiseEvent(mouseLeaveEventArgs);
            mouseFocused = null;
        }

        protected virtual void OnMouseEnter()
        {
            mouseEnterEventArgs.Handled = false;
            RaiseEvent(mouseEnterEventArgs);
            mouseFocused = this;
        }

        private readonly MouseEventArgs mouseEnterEventArgs = new(MouseEnterEvent);
        private readonly MouseEventArgs mouseLeaveEventArgs = new(MouseLeaveEvent);

        private void UpdateMouseFocus(UIElement newElement)
        {
            if (mouseFocused == newElement)
            {
                return;
            }

            mouseEnterEventArgs.Handled = false;
            mouseLeaveEventArgs.Handled = false;

            if (mouseFocused != null)
            {
                if (mouseFocused.IsAncestorOf(newElement))
                {
                    newElement.RouteEvent(mouseEnterEventArgs, mouseFocused);
                }
                else if (mouseFocused.IsDescendantOf(newElement))
                {
                    mouseFocused.RouteEvent(mouseLeaveEventArgs, newElement);
                }
                else
                {
                    var commonAncestor = mouseFocused.FindCommonVisualAncestor(newElement);
                    mouseFocused.RouteEvent(mouseLeaveEventArgs, commonAncestor);
                    newElement.RouteEvent(mouseEnterEventArgs, commonAncestor);
                }
            }
            else
            {
                newElement.RaiseEvent(mouseEnterEventArgs);
            }

            mouseFocused = newElement;
        }

        private bool deferredMeasure;

        public override sealed void InvalidateMeasure()
        {
            if (AnimationScheduler.IsUpdating)
            {
                deferredMeasure = true;
                AnimationScheduler.DeferLayout(this);
                return;
            }

            Measure(new(Width - X, Height - Y));
            InvalidateArrange();
        }

        public override sealed void InvalidateArrange()
        {
            if (AnimationScheduler.IsUpdating)
            {
                AnimationScheduler.DeferLayout(this);
                return;
            }

            Arrange(new(X, Y, Width, Height));
            RequestRedraw();
        }

        internal void FlushDeferredLayout()
        {
            if (deferredMeasure)
            {
                deferredMeasure = false;
                InvalidateMeasure();
            }
            else
            {
                InvalidateArrange();
            }
        }

        /// <summary>
        /// Draws the whole window again.
        /// </summary>
        public override void InvalidateVisual()
        {
            repaintAll = true;
            RequestRedraw();
        }

        // Asks the host for a frame, only what was marked or moved until then is drawn again.
        internal void RequestRedraw()
        {
            boundsChanged = true;
            OnInvalidateVisual?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                Mouse.Moved -= MouseMoved;
                Mouse.ButtonDown -= MouseButtonDown;
                Mouse.ButtonUp -= MouseButtonUp;
                Mouse.Wheel -= MouseWheel;

                TouchDevices.TouchDown -= TouchPressed;
                TouchDevices.TouchUp -= TouchReleased;
                TouchDevices.TouchMotion -= TouchMoved;

                Keyboard.KeyDown -= KeyboardKeyDown;
                Keyboard.KeyUp -= KeyboardKeyUp;
                Keyboard.TextInput -= KeyboardTextInput;

                Uninitialize();
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public void SetInputTransform(Matrix3x2 inputTransform)
        {
            this.inputTransform = inputTransform;
        }
    }
}