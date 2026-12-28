namespace HexaEngine.UI.Controls
{
    using Hexa.NET.Mathematics;
    using HexaEngine.UI.Graphics;
    using System.Diagnostics.CodeAnalysis;
    using System.Numerics;

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public sealed class Border : Decorator
    {
        public static readonly DependencyProperty<Brush> BackgroundProperty = DependencyProperty.Register<Border, Brush>(nameof(Background), false, new FrameworkMetadata(Brushes.Transparent) { AffectsRender = true });

        public Brush? Background { get => GetValue(BackgroundProperty); set => SetValue(BackgroundProperty, value); }

        public static readonly DependencyProperty<Brush> BorderBrushProperty = DependencyProperty.Register<Border, Brush>(nameof(BorderBrush), false, new FrameworkMetadata(Brushes.Transparent) { AffectsRender = true });

        public Brush? BorderBrush { get => GetValue(BorderBrushProperty); set => SetValue(BorderBrushProperty, value); }

        public static readonly DependencyProperty<Thickness> BorderThicknessProperty = DependencyProperty.Register<Border, Thickness>(nameof(BorderThickness), false, new FrameworkMetadata(new Thickness(0)) { AffectsMeasure = true, AffectsArrange = true });

        public Thickness BorderThickness { get => GetValue(BorderThicknessProperty); set => SetValue(BorderThicknessProperty, value); }

        public static readonly DependencyProperty<CornerRadius> CornerRadiusProperty = DependencyProperty.Register<Border, CornerRadius>(nameof(CornerRadius), false, new FrameworkMetadata(new CornerRadius(0f)) { AffectsRender = true });

        public CornerRadius CornerRadius { get => GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }

        private protected override Thickness Inset => Padding + BorderThickness;

        protected internal override bool PaintsContent => IsVisibleBrush(Background) || (BorderThickness.Size != Vector2.Zero && IsVisibleBrush(BorderBrush));

        protected override void OnRender(UICommandList commandList)
        {
            RectangleF bounds = new(0, 0, ActualWidth, ActualHeight);
            Thickness thickness = BorderThickness;
            CornerRadius radius = CornerRadius;

            Brush? background = Background;
            if (background != null && IsVisibleBrush(background))
            {
                commandList.FillBorderBackground(bounds, thickness, radius, background);
            }

            Brush? borderBrush = BorderBrush;
            if (borderBrush != null && thickness.Size != Vector2.Zero && IsVisibleBrush(borderBrush))
            {
                commandList.FillBorder(bounds, thickness, radius, borderBrush);
            }

            base.OnRender(commandList);
        }
    }
}
