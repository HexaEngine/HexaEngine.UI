namespace HexaEngine.UI.Controls.Primitives
{
    using HexaEngine.Core.Input;
    using HexaEngine.Core.Input.Events;
    using HexaEngine.Core.Windows.Events;
    using System;
    using System.Diagnostics.CodeAnalysis;

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public class ButtonBase : ContentControl
    {
        public static readonly RoutedEvent<RoutedEventArgs> ClickEvent = EventManager.Register<ButtonBase, RoutedEventArgs>(nameof(Click), RoutingStrategy.Direct);
        private ClickMode clickMode;

        static ButtonBase()
        {
            ClickEvent.AddClassHandler<ButtonBase>((x, args) => x?.OnClick(args));
        }


        public event RoutedEventHandler<RoutedEventArgs> Click
        {
            add => AddHandler(ClickEvent, value);
            remove => RemoveHandler(ClickEvent, value);
        }

        public ClickMode ClickMode { get => clickMode; set => clickMode = value; }


        protected virtual void OnClick(RoutedEventArgs args)
        {
        }

        protected override void OnMouseUp(MouseButtonEventArgs args)
        {
            if (clickMode != ClickMode.Release || args.Button != MouseButton.Left)
            {
                return;
            }

            args.Handled = true;
            RaiseEvent(new RoutedEventArgs(ClickEvent));
        }

        protected override void OnMouseDown(MouseButtonEventArgs args)
        {
            base.OnMouseDown(args);
            if (clickMode != ClickMode.Press || args.Button != MouseButton.Left)
            {
                return;
            }

            args.Handled = true;
            RaiseEvent(new RoutedEventArgs(ClickEvent));
        }

        protected override void OnTouchDown(TouchEventArgs args)
        {
            base.OnTouchDown(args);
            if (clickMode == ClickMode.Release)
            {
                return;
            }

            args.Handled = true;
            RaiseEvent(new RoutedEventArgs(ClickEvent));
        }

        protected override void OnTouchUp(TouchEventArgs args)
        {
            if (clickMode != ClickMode.Release)
            {
                return;
            }

            var position = GetTouchPosition(args.X, args.Y);
            if (!BoundingBox.Contains(position))
            {
                return;
            }

            args.Handled = true;
            RaiseEvent(new RoutedEventArgs(ClickEvent));
        }

        protected override void OnMouseMove(MouseMoveEventArgs args)
        {
            if (clickMode != ClickMode.Hover)
            {
                return;
            }

            args.Handled = true;
            RaiseEvent(new RoutedEventArgs(ClickEvent));
        }
    }
}