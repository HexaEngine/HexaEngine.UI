namespace HexaEngine.UI.Animation
{
    public sealed class ThicknessAnimation : AnimationTimeline<Thickness>
    {
        protected internal override Thickness Interpolate(Thickness from, Thickness to, float progress)
        {
            float left = from.Left + (to.Left - from.Left) * progress;
            float top = from.Top + (to.Top - from.Top) * progress;
            float right = from.Right + (to.Right - from.Right) * progress;
            float bottom = from.Bottom + (to.Bottom - from.Bottom) * progress;
            return new Thickness(left, top, right, bottom);
        }
    }
}
