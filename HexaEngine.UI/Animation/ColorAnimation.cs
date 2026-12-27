namespace HexaEngine.UI.Animation
{
    using Hexa.NET.Mathematics;
    using HexaEngine.UI.Graphics;
    using System.Numerics;

    /// <summary>
    /// Animates a <see cref="Color"/> property, or the color of a <see cref="Brush"/> property.
    /// </summary>
    public sealed class ColorAnimation : AnimationTimeline<Color>
    {
        protected internal override Color Interpolate(Color from, Color to, float progress)
        {
            Vector4 start = from;
            Vector4 end = to;
            Vector4 value = start + (end - start) * progress;
            return new Color(value.X, value.Y, value.Z, value.W);
        }

        internal override AnimationClock CreateClock(DependencyObject target, DependencyProperty property)
        {
            if (property is not DependencyProperty<Brush> brushProperty)
            {
                return base.CreateClock(target, property);
            }

            Color from = From ?? GetColor(target.GetValue(brushProperty), property);
            Color to = To ?? GetColor(target.GetBaseValue(brushProperty), property);

            AnimatedValue<Brush> slot = target.GetAnimationSlot(brushProperty);
            return new BrushColorAnimationClock(target, brushProperty, this, slot, from, to);
        }

        private static Color GetColor(Brush? brush, DependencyProperty property)
        {
            if (brush is SolidColorBrush solid)
            {
                return solid.Color;
            }

            throw new InvalidOperationException($"'{property.Name}' is not a solid color brush, set both From and To.");
        }
    }
}
