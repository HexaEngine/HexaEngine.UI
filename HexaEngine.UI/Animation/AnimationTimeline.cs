namespace HexaEngine.UI.Animation
{
    /// <summary>
    /// A timeline that animates one dependency property.
    /// </summary>
    public abstract class AnimationTimeline : Timeline
    {
        /// <summary>
        /// The name of the element a <see cref="Storyboard"/> animates, the storyboard root when not set.
        /// </summary>
        public string? TargetName { get; set; }

        /// <summary>
        /// The property a <see cref="Storyboard"/> animates.
        /// </summary>
        public DependencyProperty? TargetProperty { get; set; }

        internal abstract AnimationClock CreateClock(DependencyObject target, DependencyProperty property);
    }

    public abstract class AnimationTimeline<T> : AnimationTimeline where T : struct
    {
        /// <summary>
        /// The start value, the current value of the property when not set.
        /// </summary>
        public T? From { get; set; }

        /// <summary>
        /// The end value, the local or style value of the property when not set.
        /// </summary>
        public T? To { get; set; }

        protected internal abstract T Interpolate(T from, T to, float progress);

        internal override AnimationClock CreateClock(DependencyObject target, DependencyProperty property)
        {
            if (property is not DependencyProperty<T> typed)
            {
                throw new InvalidOperationException($"'{GetType().Name}' cannot animate '{property.Name}' of type '{property.PropertyType.Name}'.");
            }

            T from = From ?? target.GetValue(typed);
            T to = To ?? target.GetBaseValue(typed);

            Validate(from, property);
            Validate(to, property);

            AnimatedValue<T> slot = target.GetAnimationSlot(typed);
            return new ValueAnimationClock<T>(target, typed, this, slot, from, to);
        }

        private protected virtual void Validate(T value, DependencyProperty property)
        {
        }
    }
}
