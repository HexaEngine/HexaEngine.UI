namespace HexaEngine.UI.Animation
{
    // The animation layer of one property on one object, it takes precedence over local and style values.
    internal abstract class AnimatedValue
    {
        public AnimationClock? Owner;

        // False until the first animation that drives the property has passed its BeginTime.
        public bool HasValue;

        public abstract object? BoxedValue { get; }
    }

    internal sealed class AnimatedValue<T> : AnimatedValue
    {
        public T Value = default!;

        public override object? BoxedValue => Value;
    }
}
