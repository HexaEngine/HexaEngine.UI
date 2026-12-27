namespace HexaEngine.UI.Animation
{
    /// <summary>
    /// Something that is advanced once per frame by the <see cref="AnimationScheduler"/>.
    /// </summary>
    public interface IAnimatable
    {
        /// <summary>
        /// Advances by <paramref name="deltaTime"/> seconds.
        /// </summary>
        /// <returns><see langword="true"/> when the scheduler should remove it.</returns>
        bool Update(float deltaTime);
    }
}
