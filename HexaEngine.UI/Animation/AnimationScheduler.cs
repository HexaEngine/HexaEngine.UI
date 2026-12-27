namespace HexaEngine.UI.Animation
{
    /// <summary>
    /// Drives all running animations. The host calls <see cref="Tick()"/> once per frame on the UI thread before rendering.
    /// </summary>
    public class AnimationScheduler
    {
        private static readonly List<IAnimatable?> animatables = new();
        private static readonly List<AnimationClock> completed = new();
        private static readonly List<Window> pendingLayouts = new();
        private static readonly Lock _lock = new();
        private static bool ticking;

        internal static bool IsUpdating { get; private set; }

        public static void AddAnimatable(IAnimatable animatable)
        {
            lock (_lock)
            {
                animatables.Add(animatable);
            }
        }

        public static void RemoveAnimatable(IAnimatable animatable)
        {
            lock (_lock)
            {
                int index = animatables.IndexOf(animatable);
                if (index < 0)
                {
                    return;
                }

                if (ticking)
                {
                    animatables[index] = null;
                }
                else
                {
                    animatables.RemoveAt(index);
                }
            }
        }

        internal static void DeferLayout(Window window)
        {
            if (!pendingLayouts.Contains(window))
            {
                pendingLayouts.Add(window);
            }
        }

        internal static void QueueCompleted(AnimationClock clock)
        {
            completed.Add(clock);
        }

        public static void Tick()
        {
            Tick(Time.Delta);
        }

        public static void Tick(float deltaTime)
        {
            lock (_lock)
            {
                // A completion handler or property callback must not restart the frame.
                if (ticking)
                {
                    return;
                }

                ticking = true;
                try
                {
                    UpdateAll(deltaTime);
                    FlushLayouts();

                    for (int i = 0; i < completed.Count; i++)
                    {
                        completed[i].RaiseCompleted();
                    }
                }
                finally
                {
                    completed.Clear();
                    animatables.RemoveAll(static x => x == null);
                    ticking = false;
                }
            }
        }

        private static void UpdateAll(float deltaTime)
        {
            // Window layout is deferred so it runs once per frame, not once per animated value.
            IsUpdating = true;
            try
            {
                // Entries added during the loop start on the next frame.
                int count = animatables.Count;
                for (int i = 0; i < count; i++)
                {
                    IAnimatable? animatable = animatables[i];
                    if (animatable != null && animatable.Update(deltaTime))
                    {
                        animatables[i] = null;
                    }
                }
            }
            finally
            {
                IsUpdating = false;
            }
        }

        private static void FlushLayouts()
        {
            for (int i = 0; i < pendingLayouts.Count; i++)
            {
                pendingLayouts[i].FlushDeferredLayout();
            }

            pendingLayouts.Clear();
        }
    }
}
