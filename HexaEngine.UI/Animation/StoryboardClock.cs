namespace HexaEngine.UI.Animation
{
    /// <summary>
    /// The clocks started by one <see cref="Storyboard.Begin"/> call.
    /// </summary>
    public sealed class StoryboardClock
    {
        private readonly AnimationClock[] clocks;
        private int completedCount;

        internal StoryboardClock(AnimationClock[] clocks)
        {
            this.clocks = clocks;
        }

        public bool IsCompleted => completedCount == clocks.Length;

        /// <summary>
        /// Raised when every animation has finished. Not raised if one of them was stopped or replaced.
        /// </summary>
        public event EventHandler? Completed;

        public void Pause()
        {
            for (int i = 0; i < clocks.Length; i++)
            {
                clocks[i].Pause();
            }
        }

        public void Resume()
        {
            for (int i = 0; i < clocks.Length; i++)
            {
                clocks[i].Resume();
            }
        }

        public void Stop()
        {
            for (int i = 0; i < clocks.Length; i++)
            {
                clocks[i].Stop();
            }
        }

        internal void ClockCompleted()
        {
            completedCount++;
            if (IsCompleted)
            {
                Completed?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
