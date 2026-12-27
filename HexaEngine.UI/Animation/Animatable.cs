namespace HexaEngine.UI.Animation
{
    public abstract class Animatable : DependencyObject
    {
        private Type? type;

        public override Type DependencyObjectType => type ??= GetType();
    }
}
