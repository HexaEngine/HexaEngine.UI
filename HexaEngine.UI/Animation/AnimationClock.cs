namespace HexaEngine.UI.Animation
{
    /// <summary>
    /// One running instance of an <see cref="AnimationTimeline"/> on one object. The timing is copied when it starts,
    /// so a timeline can be reused and changed without affecting clocks that already run.
    /// </summary>
    public abstract class AnimationClock : IAnimatable
    {
        private readonly AnimationTimeline timeline;
        private readonly double beginTime;
        private readonly double duration;
        private readonly double repeatCount;
        private readonly bool autoReverse;
        private readonly float acceleration;
        private readonly float deceleration;
        private readonly FillBehavior fillBehavior;
        private readonly EasingFunction easingFunction;
        private readonly EasingMode easingMode;
        private readonly Func<float, float>? customEasing;
        private double elapsed;
        private bool stopped;
        private bool wasInitialized;

        internal StoryboardClock? Group;

        private protected AnimationClock(DependencyObject target, DependencyProperty property, AnimationTimeline timeline)
        {
            Target = target;
            TargetProperty = property;
            this.timeline = timeline;
            beginTime = timeline.BeginTime.TotalSeconds;
            duration = timeline.Duration.TimeSpan.TotalSeconds;
            repeatCount = timeline.RepeatBehavior.Count;
            autoReverse = timeline.AutoReverse;
            acceleration = (float)timeline.AccelerationRatio;
            deceleration = (float)timeline.DecelerationRatio;
            fillBehavior = timeline.FillBehavior;
            easingFunction = timeline.EasingFunction;
            easingMode = timeline.EasingMode;
            customEasing = timeline.CustomEasing;

            if (acceleration < 0 || deceleration < 0 || acceleration + deceleration > 1)
            {
                throw new InvalidOperationException("AccelerationRatio and DecelerationRatio must be positive and add up to at most 1.");
            }

            wasInitialized = target is UIElement { IsInitialized: true };
        }

        public DependencyObject Target { get; }

        public DependencyProperty TargetProperty { get; }

        public bool IsPaused { get; private set; }

        public bool IsCompleted { get; private set; }

        public event EventHandler? Completed;

        public void Pause()
        {
            IsPaused = true;
        }

        public void Resume()
        {
            IsPaused = false;
        }

        /// <summary>
        /// Stops the animation and returns the property to its local or style value. Completion is not raised.
        /// </summary>
        public void Stop()
        {
            stopped = true;
            Target.ReleaseAnimation(this);
        }

        // Keeps the current value in place for the clock that takes over.
        internal void Detach()
        {
            stopped = true;
        }

        public bool Update(float deltaTime)
        {
            if (stopped || IsCompleted)
            {
                return true;
            }

            if (Target is UIElement element)
            {
                if (element.IsInitialized)
                {
                    wasInitialized = true;
                }
                else if (wasInitialized)
                {
                    Stop();
                    return true;
                }
            }

            if (IsPaused)
            {
                return false;
            }

            elapsed += deltaTime;
            double time = elapsed - beginTime;
            if (time < 0)
            {
                return false;
            }

            double iterationLength = autoReverse ? duration * 2 : duration;
            double activeLength = iterationLength <= 0 ? 0 : iterationLength * repeatCount;
            bool finished = time >= activeLength;
            if (finished)
            {
                time = activeLength;
            }

            Apply(GetProgress(time, iterationLength, finished));

            // A property callback may have stopped or replaced this clock.
            if (stopped)
            {
                return true;
            }

            if (!finished)
            {
                return false;
            }

            IsCompleted = true;
            if (fillBehavior == FillBehavior.Stop)
            {
                Target.ReleaseAnimation(this);
            }

            AnimationScheduler.QueueCompleted(this);
            return true;
        }

        private float GetProgress(double time, double iterationLength, bool finished)
        {
            double fraction = 1;
            if (iterationLength > 0)
            {
                double iterations = time / iterationLength;
                fraction = iterations - Math.Floor(iterations);

                // The end of the last iteration is not the start of the next one.
                if (finished && fraction == 0)
                {
                    fraction = 1;
                }
            }

            float progress = (float)fraction;
            if (autoReverse)
            {
                progress *= 2;
                if (progress > 1)
                {
                    progress = 2 - progress;
                }
            }

            progress = ApplyAcceleration(progress);

            if (customEasing != null)
            {
                return customEasing(progress);
            }

            return Easing.Ease(easingFunction, easingMode, progress);
        }

        private float ApplyAcceleration(float t)
        {
            if (acceleration == 0 && deceleration == 0)
            {
                return t;
            }

            float maxRate = 2 / (2 - acceleration - deceleration);
            if (t < acceleration)
            {
                return maxRate * t * t / (2 * acceleration);
            }

            if (t <= 1 - deceleration)
            {
                return maxRate * (t - acceleration / 2);
            }

            float remaining = 1 - t;
            return 1 - maxRate * remaining * remaining / (2 * deceleration);
        }

        private protected abstract void Apply(float progress);

        internal void RaiseCompleted()
        {
            Completed?.Invoke(this, EventArgs.Empty);
            timeline.RaiseCompleted(this);
            Group?.ClockCompleted();
        }
    }

    internal sealed class ValueAnimationClock<T> : AnimationClock where T : struct
    {
        private readonly AnimationTimeline<T> animation;
        private readonly DependencyProperty<T> property;
        private readonly AnimatedValue<T> slot;
        private readonly T from;
        private readonly T to;

        public ValueAnimationClock(DependencyObject target, DependencyProperty<T> property, AnimationTimeline<T> animation, AnimatedValue<T> slot, T from, T to) : base(target, property, animation)
        {
            this.animation = animation;
            this.property = property;
            this.slot = slot;
            this.from = from;
            this.to = to;
        }

        private protected override void Apply(float progress)
        {
            T value = animation.Interpolate(from, to, progress);
            T current = slot.Value;
            if (!slot.HasValue)
            {
                current = Target.GetValue(property);
            }

            slot.Value = value;
            slot.HasValue = true;

            if (!EqualityComparer<T>.Default.Equals(current, value))
            {
                Target.NotifyAnimatedValueChanged(TargetProperty, current, value);
            }
        }
    }
}
