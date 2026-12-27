namespace HexaEngine.UI.Animation
{
    using System.Numerics;

    public sealed class Vector2Animation : AnimationTimeline<Vector2>
    {
        protected internal override Vector2 Interpolate(Vector2 from, Vector2 to, float progress)
        {
            return from + (to - from) * progress;
        }
    }
}
