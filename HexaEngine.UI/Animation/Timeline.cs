namespace HexaEngine.UI.Animation
{
    public abstract class Timeline : Animatable
    {
        public static readonly DependencyProperty<double> AccelerationRatioProperty = DependencyProperty.Register<Timeline, double>(nameof(AccelerationRatio), false, new FrameworkMetadata(0.0));

        public double AccelerationRatio { get => GetValue(AccelerationRatioProperty); set => SetValue(AccelerationRatioProperty, value); }

        public static readonly DependencyProperty<bool> AutoReverseProperty = DependencyProperty.Register<Timeline, bool>(nameof(AutoReverse), false, new FrameworkMetadata(false));

        public bool AutoReverse { get => GetValue(AutoReverseProperty); set => SetValue(AutoReverseProperty, value); }

        public static readonly DependencyProperty<TimeSpan> BeginTimeProperty = DependencyProperty.Register<Timeline, TimeSpan>(nameof(BeginTime), false, new FrameworkMetadata(TimeSpan.Zero));

        public TimeSpan BeginTime { get => GetValue(BeginTimeProperty); set => SetValue(BeginTimeProperty, value); }

        public static readonly DependencyProperty<double> DecelerationRatioProperty = DependencyProperty.Register<Timeline, double>(nameof(DecelerationRatio), false, new FrameworkMetadata(0.0));

        public double DecelerationRatio { get => GetValue(DecelerationRatioProperty); set => SetValue(DecelerationRatioProperty, value); }

        public static readonly DependencyProperty<Duration> DurationProperty = DependencyProperty.Register<Timeline, Duration>(nameof(Duration), false, new FrameworkMetadata(Duration.FromSeconds(1)));

        public Duration Duration { get => GetValue(DurationProperty); set => SetValue(DurationProperty, value); }

        public static readonly DependencyProperty<RepeatBehavior> RepeatBehaviorProperty = DependencyProperty.Register<Timeline, RepeatBehavior>(nameof(RepeatBehavior), false, new FrameworkMetadata(RepeatBehavior.Once));

        public RepeatBehavior RepeatBehavior { get => GetValue(RepeatBehaviorProperty); set => SetValue(RepeatBehaviorProperty, value); }

        public static readonly DependencyProperty<FillBehavior> FillBehaviorProperty = DependencyProperty.Register<Timeline, FillBehavior>(nameof(FillBehavior), false, new FrameworkMetadata(FillBehavior.HoldEnd));

        public FillBehavior FillBehavior { get => GetValue(FillBehaviorProperty); set => SetValue(FillBehaviorProperty, value); }

        public static readonly DependencyProperty<EasingFunction> EasingFunctionProperty = DependencyProperty.Register<Timeline, EasingFunction>(nameof(EasingFunction), false, new FrameworkMetadata(EasingFunction.Linear));

        public EasingFunction EasingFunction { get => GetValue(EasingFunctionProperty); set => SetValue(EasingFunctionProperty, value); }

        public static readonly DependencyProperty<EasingMode> EasingModeProperty = DependencyProperty.Register<Timeline, EasingMode>(nameof(EasingMode), false, new FrameworkMetadata(EasingMode.Out));

        public EasingMode EasingMode { get => GetValue(EasingModeProperty); set => SetValue(EasingModeProperty, value); }

        /// <summary>
        /// Maps linear progress to eased progress, replaces <see cref="EasingFunction"/> when set.
        /// </summary>
        public Func<float, float>? CustomEasing { get; set; }

        /// <summary>
        /// Raised when a clock created from this timeline finishes. The sender is the <see cref="AnimationClock"/>.
        /// </summary>
        public event EventHandler? Completed;

        internal void RaiseCompleted(AnimationClock clock)
        {
            Completed?.Invoke(clock, EventArgs.Empty);
        }
    }
}
