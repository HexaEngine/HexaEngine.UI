namespace HexaEngine.UI.Animation
{
    public sealed class FloatAnimation : AnimationTimeline<float>
    {
        protected internal override float Interpolate(float from, float to, float progress)
        {
            return from + (to - from) * progress;
        }

        private protected override void Validate(float value, DependencyProperty property)
        {
            if (!float.IsFinite(value))
            {
                throw new InvalidOperationException($"Cannot animate '{property.Name}' from or to {value}, set From and To or give the property a value first.");
            }
        }
    }
}
