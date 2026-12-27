namespace HexaEngine.UI.Animation
{
    public readonly struct RepeatBehavior : IEquatable<RepeatBehavior>
    {
        public RepeatBehavior(double count)
        {
            if (!(count > 0))
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            Count = count;
        }

        /// <summary>
        /// The number of iterations, <see cref="double.PositiveInfinity"/> repeats until stopped.
        /// </summary>
        public double Count { get; }

        public static RepeatBehavior Once => new(1);

        public static RepeatBehavior Forever => new(double.PositiveInfinity);

        public bool Equals(RepeatBehavior other) => Count == other.Count;

        public override bool Equals(object? obj) => obj is RepeatBehavior behavior && Equals(behavior);

        public override int GetHashCode() => Count.GetHashCode();

        public static bool operator ==(RepeatBehavior left, RepeatBehavior right) => left.Equals(right);

        public static bool operator !=(RepeatBehavior left, RepeatBehavior right) => !left.Equals(right);
    }
}
