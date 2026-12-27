namespace HexaEngine.UI.Controls
{
    using HexaEngine.Core.Input.Events;
    using HexaEngine.UI.Controls.Primitives;
    using HexaEngine.UI.Graphics;
    using System.Diagnostics.CodeAnalysis;

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public class Button : ButtonBase
    {
        public Button()
        {
            Focusable = true;
        }

        public static readonly DependencyProperty<Brush> HighlightBrushProperty = DependencyProperty.Register<Button, Brush>(nameof(HighlightBrush), false, new(Brushes.LightGray));

        public Brush? HighlightBrush { get => GetValue(HighlightBrushProperty); set => SetValue(HighlightBrushProperty, value); }

        protected override Brush? CurrentBackground => IsMouseOver ? HighlightBrush : Background;

        protected override void OnMouseEnter(MouseEventArgs args)
        {
            base.OnMouseEnter(args);
            InvalidateVisual();
        }

        protected override void OnMouseLeave(MouseEventArgs args)
        {
            base.OnMouseLeave(args);
            InvalidateVisual();
        }
    }
}