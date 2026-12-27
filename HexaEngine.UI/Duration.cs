namespace HexaEngine.UI
{
    public readonly struct Duration : IEquatable<Duration>
    {
        public Duration(TimeSpan timeSpan)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(timeSpan, TimeSpan.Zero);
            TimeSpan = timeSpan;
        }

        public TimeSpan TimeSpan { get; }

        public static Duration FromSeconds(double seconds) => new(TimeSpan.FromSeconds(seconds));

        public static implicit operator Duration(TimeSpan timeSpan) => new(timeSpan);

        public bool Equals(Duration other) => TimeSpan == other.TimeSpan;

        public override bool Equals(object? obj) => obj is Duration duration && Equals(duration);

        public override int GetHashCode() => TimeSpan.GetHashCode();

        public static bool operator ==(Duration left, Duration right) => left.Equals(right);

        public static bool operator !=(Duration left, Duration right) => !left.Equals(right);

        public override string ToString() => TimeSpan.ToString();
    }
}
