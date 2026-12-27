namespace HexaEngine.UI.Animation
{
    public enum FillBehavior
    {
        /// <summary>
        /// The property keeps the final animated value until the animation is removed.
        /// </summary>
        HoldEnd,

        /// <summary>
        /// The property returns to its local or style value.
        /// </summary>
        Stop,
    }
}
