namespace HexaEngine.UI.Animation
{
    using HexaEngine.UI.Markup;

    /// <summary>
    /// A set of animations that start together. It can be shared, every <see cref="Begin"/> creates its own clocks.
    /// </summary>
    [ContentProperty("Children")]
    public class Storyboard : Animatable
    {
        public List<AnimationTimeline> Children { get; } = new();

        /// <summary>
        /// Starts every child animation on <paramref name="root"/> or on the element below it named by <see cref="AnimationTimeline.TargetName"/>.
        /// </summary>
        public StoryboardClock Begin(FrameworkElement root)
        {
            ArgumentNullException.ThrowIfNull(root);

            AnimationClock[] clocks = new AnimationClock[Children.Count];
            StoryboardClock storyboardClock = new(clocks);
            for (int i = 0; i < clocks.Length; i++)
            {
                AnimationTimeline animation = Children[i];
                DependencyProperty property = animation.TargetProperty ?? throw new InvalidOperationException("A storyboard animation needs a TargetProperty.");

                DependencyObject target = root;
                if (!string.IsNullOrEmpty(animation.TargetName))
                {
                    target = FindByName(root, animation.TargetName) ?? throw new InvalidOperationException($"No element named '{animation.TargetName}' below '{root.DependencyObjectType.Name}'.");
                }

                AnimationClock clock = target.StartAnimation(property, animation);
                clock.Group = storyboardClock;
                clocks[i] = clock;
            }

            return storyboardClock;
        }

        private static Visual? FindByName(Visual visual, string name)
        {
            if (visual.Name == name)
            {
                return visual;
            }

            VisualCollection children = visual.VisualChildren;
            for (int i = 0; i < children.Count; i++)
            {
                Visual? result = FindByName(children[i], name);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }
    }
}
