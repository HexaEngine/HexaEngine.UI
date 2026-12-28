namespace HexaEngine.UI
{
    /// <summary>
    /// Grants write access to a read-only dependency property. The registering type keeps it private.
    /// </summary>
    public sealed class DependencyPropertyKey<TType>
    {
        internal DependencyPropertyKey(DependencyProperty<TType> property)
        {
            Property = property;
        }

        public DependencyProperty<TType> Property { get; }
    }
}
