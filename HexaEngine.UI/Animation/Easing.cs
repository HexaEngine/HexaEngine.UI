namespace HexaEngine.UI.Animation
{
    public enum EasingFunction
    {
        Linear,
        Quadratic,
        Cubic,
        Quartic,
        Quintic,
        Sine,
        Exponential,
        Circle,
        Back,
        Elastic,
        Bounce,
    }

    public enum EasingMode
    {
        In,
        Out,
        InOut,
    }

    public static class Easing
    {
        public static float Ease(EasingFunction function, EasingMode mode, float t)
        {
            if (function == EasingFunction.Linear)
            {
                return t;
            }

            switch (mode)
            {
                case EasingMode.In:
                    return EaseIn(function, t);

                case EasingMode.Out:
                    return 1 - EaseIn(function, 1 - t);

                default:
                    if (t < 0.5f)
                    {
                        return EaseIn(function, t * 2) * 0.5f;
                    }

                    return 1 - EaseIn(function, (1 - t) * 2) * 0.5f;
            }
        }

        private static float EaseIn(EasingFunction function, float t)
        {
            // Exact end points, several curves only approach them.
            if (t <= 0)
            {
                return 0;
            }

            if (t >= 1)
            {
                return 1;
            }

            switch (function)
            {
                case EasingFunction.Quadratic:
                    return t * t;

                case EasingFunction.Cubic:
                    return t * t * t;

                case EasingFunction.Quartic:
                    return t * t * t * t;

                case EasingFunction.Quintic:
                    return t * t * t * t * t;

                case EasingFunction.Sine:
                    return 1 - MathF.Cos(t * MathF.PI * 0.5f);

                case EasingFunction.Exponential:
                    return MathF.Pow(2, 10 * (t - 1));

                case EasingFunction.Circle:
                    return 1 - MathF.Sqrt(1 - t * t);

                case EasingFunction.Back:
                    return t * t * (2.70158f * t - 1.70158f);

                case EasingFunction.Elastic:
                    return -MathF.Pow(2, 10 * (t - 1)) * MathF.Sin((t - 1.075f) * (2 * MathF.PI) / 0.3f);

                case EasingFunction.Bounce:
                    return 1 - BounceOut(1 - t);

                default:
                    return t;
            }
        }

        private static float BounceOut(float t)
        {
            const float strength = 7.5625f;
            const float period = 2.75f;

            if (t < 1 / period)
            {
                return strength * t * t;
            }

            if (t < 2 / period)
            {
                t -= 1.5f / period;
                return strength * t * t + 0.75f;
            }

            if (t < 2.5f / period)
            {
                t -= 2.25f / period;
                return strength * t * t + 0.9375f;
            }

            t -= 2.625f / period;
            return strength * t * t + 0.984375f;
        }
    }
}
