namespace HexaEngine.UI
{
    using HexaEngine.UI.Animation;

    public partial class DependencyObject
    {
        private Dictionary<DependencyProperty, AnimatedValue>? animatedValues;

        /// <summary>
        /// Starts <paramref name="animation"/> on <paramref name="dp"/>, replacing an animation already running on it.
        /// Passing <see langword="null"/> removes the animation and restores the local or style value.
        /// </summary>
        public AnimationClock? BeginAnimation(DependencyProperty dp, AnimationTimeline? animation)
        {
            ArgumentNullException.ThrowIfNull(dp);
            if (animation == null)
            {
                RemoveAnimation(dp);
                return null;
            }

            return StartAnimation(dp, animation);
        }

        internal AnimationClock StartAnimation(DependencyProperty dp, AnimationTimeline animation)
        {
            if (dp.ReadOnly) ThrowReadOnly(dp);

            if (dp.GetMetadata(this) == null)
            {
                throw new ArgumentException($"'{dp.Name}' is not registered with type '{DependencyObjectType}'");
            }

            AnimationClock clock = animation.CreateClock(this, dp);
            AnimatedValue slot = animatedValues![dp];
            slot.Owner?.Detach();
            slot.Owner = clock;
            AnimationScheduler.AddAnimatable(clock);
            return clock;
        }

        internal AnimatedValue<TType> GetAnimationSlot<TType>(DependencyProperty<TType> dp)
        {
            animatedValues ??= new();
            if (animatedValues.TryGetValue(dp, out var existing))
            {
                return (AnimatedValue<TType>)existing;
            }

            AnimatedValue<TType> slot = new();
            animatedValues.Add(dp, slot);
            return slot;
        }

        internal TType GetBaseValue<TType>(DependencyProperty<TType> dp)
        {
            if (properties.TryGetValue(dp, out var value))
            {
                return (TType)value!;
            }

            PropertyMetadata metadata = dp.GetMetadata(this) ?? throw new ArgumentException($"'{dp.Name}' is not registered with type '{DependencyObjectType}'");
            return (TType)metadata.DefaultValue!;
        }

        private bool IsAnimated(DependencyProperty dp)
        {
            return animatedValues != null && animatedValues.TryGetValue(dp, out var animated) && animated.HasValue;
        }

        internal void ReleaseAnimation(AnimationClock clock)
        {
            if (animatedValues != null && animatedValues.TryGetValue(clock.TargetProperty, out var slot) && slot.Owner == clock)
            {
                RemoveAnimation(clock.TargetProperty);
            }
        }

        private void RemoveAnimation(DependencyProperty dp)
        {
            if (animatedValues == null || !animatedValues.Remove(dp, out var slot))
            {
                return;
            }

            slot.Owner?.Detach();
            if (slot.HasValue)
            {
                NotifyAnimatedValueChanged(dp, slot.BoxedValue, GetValue(dp));
            }
        }

        /// <summary>
        /// Called for every frame an animation changes a property that has no <see cref="PropertyMetadata.PropertyChangedCallback"/>.
        /// Properties with one report through <see cref="OnPropertyChanged"/> as usual.
        /// </summary>
        protected virtual void OnAnimatedPropertyChanged(DependencyProperty dp)
        {
        }

        // Generic so that values are only boxed when a callback asks for them. Bindings are not written back.
        internal void NotifyAnimatedValueChanged<TType>(DependencyProperty dp, TType oldValue, TType newValue)
        {
            PropertyMetadata metadata = dp.GetMetadata(this)!;
            if (metadata.PropertyChangedCallback == null)
            {
                OnAnimatedPropertyChanged(dp);
            }
            else
            {
                DependencyPropertyChangedEventArgs e = new(dp, oldValue, newValue);
                OnPropertyChanged(e);
                metadata.PropertyChangedCallback.Invoke(this, e);
            }

            if (this is UIElement element)
            {
                Invalidate(element, metadata);

                // Several properties, brushes for example, carry no render flag.
                element.InvalidateVisual();
            }
        }

        private static void Invalidate(UIElement element, PropertyMetadata metadata)
        {
            if (metadata is not FrameworkMetadata frameworkMetadata)
            {
                return;
            }

            if (frameworkMetadata.AffectsMeasure || frameworkMetadata.AffectsParentMeasure)
            {
                element.InvalidateMeasure();
            }

            if (frameworkMetadata.AffectsArrange || frameworkMetadata.AffectsParentArrange)
            {
                element.InvalidateArrange();
            }
        }
    }
}
