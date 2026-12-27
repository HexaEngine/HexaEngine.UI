namespace HexaEngine.UI.Animation
{
    using Hexa.NET.Mathematics;
    using HexaEngine.UI.Graphics;

    // Brushes are shared between elements, so the clock animates a brush of its own.
    internal sealed class BrushColorAnimationClock : AnimationClock
    {
        private readonly ColorAnimation animation;
        private readonly DependencyProperty<Brush> property;
        private readonly AnimatedValue<Brush> slot;
        private readonly SolidColorBrush brush;
        private readonly Color from;
        private readonly Color to;

        public BrushColorAnimationClock(DependencyObject target, DependencyProperty<Brush> property, ColorAnimation animation, AnimatedValue<Brush> slot, Color from, Color to) : base(target, property, animation)
        {
            this.animation = animation;
            this.property = property;
            this.slot = slot;
            this.from = from;
            this.to = to;

            if (slot.HasValue && slot.Value is SolidColorBrush owned)
            {
                brush = owned;
            }
            else
            {
                brush = new SolidColorBrush(from);
            }
        }

        private protected override void Apply(float progress)
        {
            Brush? current = slot.Value;
            if (!slot.HasValue)
            {
                current = Target.GetValue(property);
            }

            brush.Color = animation.Interpolate(from, to, progress);
            slot.Value = brush;
            slot.HasValue = true;

            // The brush instance stays the same while its color changes, so this cannot compare values.
            Target.NotifyAnimatedValueChanged<Brush?>(TargetProperty, current, brush);
        }
    }
}
